import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { AdminRoom, AdminService, AdminUser, BookingStatus } from '../../../_service/admin.service';
import { NewBookingFormComponent } from './new-booking-form.component';

const guest = (id: number, fullName: string, role = 2): AdminUser => ({
  id, fullName, email: `${fullName.split(' ')[0]}@example.com`, role, phoneNumber: '1',
  createdAt: '2026-01-01', isDeleted: false, deletedAt: null,
});
const room = (id: number, roomNumber: string, pricePerNight: number): AdminRoom => ({
  id, roomNumber, roomType: 0, pricePerNight, status: 0, roomDetails: '',
});

describe('NewBookingFormComponent', () => {
  let fixture: ComponentFixture<NewBookingFormComponent>;
  let form: NewBookingFormComponent;
  let admin: jasmine.SpyObj<AdminService>;

  beforeEach(async () => {
    admin = jasmine.createSpyObj<AdminService>('AdminService', ['getUsers', 'getAvailableRooms', 'createBooking']);
    admin.getUsers.and.returnValue(of([guest(1, 'hotel admin', 0), guest(2, 'sara khan'), guest(3, 'ali raza')]));
    admin.getAvailableRooms.and.returnValue(of([room(20, '201', 15000), room(10, '101', 9000)]));
    admin.createBooking.and.returnValue(of({ bookingIntegerId: 77 }));

    await TestBed.configureTestingModule({
      imports: [NewBookingFormComponent],
      providers: [{ provide: AdminService, useValue: admin }],
    }).compileComponents();

    fixture = TestBed.createComponent(NewBookingFormComponent);
    form = fixture.componentInstance;
    fixture.detectChanges();
  });

  const pickDates = (checkIn: string, checkOut: string) => {
    form.checkIn = checkIn;
    form.checkOut = checkOut;
    form.onDatesChanged();
  };

  it('lists guests but not admin accounts, sorted by name', () => {
    expect(form.guests.map(g => g.fullName)).toEqual(['ali raza', 'sara khan']);
  });

  it('searches rooms as soon as both dates are valid, sorted by room number', () => {
    pickDates('2027-01-10', '2027-01-08');
    expect(admin.getAvailableRooms).not.toHaveBeenCalled();
    pickDates('2027-01-10', '2027-01-13');
    expect(admin.getAvailableRooms).toHaveBeenCalledOnceWith('2027-01-10', '2027-01-13');
    expect(form.rooms.map(r => r.roomNumber)).toEqual(['101', '201']);
  });

  it('shows nights and total for the chosen room', () => {
    pickDates('2027-01-10', '2027-01-13');
    form.roomId = 10;
    expect(form.nights).toBe(3);
    expect(form.total).toBe(27000);
  });

  it('cannot submit until guest, dates and room are chosen', () => {
    expect(form.canSubmit).toBeFalse();
    form.userId = 2;
    pickDates('2027-01-10', '2027-01-13');
    expect(form.canSubmit).toBeFalse();
    form.roomId = 10;
    expect(form.canSubmit).toBeTrue();
  });

  it('requires a name and a valid email for a new guest', () => {
    form.guestMode = 'new';
    pickDates('2027-01-10', '2027-01-13');
    form.roomId = 10;
    form.newGuest = { fullName: 'Walk In', email: 'not-an-email', phoneNumber: '' };
    expect(form.canSubmit).toBeFalse();
    form.newGuest.email = 'walk.in@example.com';
    expect(form.canSubmit).toBeTrue();
  });

  it('sends an existing guest by id, defaulting to Confirmed', () => {
    const created = jasmine.createSpy('created');
    form.created.subscribe(created);
    form.userId = 2;
    pickDates('2027-01-10', '2027-01-13');
    form.roomId = 10;
    form.submit();
    expect(admin.createBooking).toHaveBeenCalledOnceWith({
      userId: 2, newGuest: null, roomID: 10, checkInDate: '2027-01-10', checkOutDate: '2027-01-13', status: BookingStatus.Confirmed,
    });
    expect(created).toHaveBeenCalledOnceWith({ bookingId: 77, guestName: 'sara khan' });
  });

  it('sends new guest details (trimmed) instead of an id', () => {
    form.guestMode = 'new';
    form.userId = 2;
    form.newGuest = { fullName: '  Walk In  ', email: ' walk.in@example.com ', phoneNumber: '0300' };
    form.status = BookingStatus.Pending;
    pickDates('2027-01-10', '2027-01-12');
    form.roomId = 20;
    form.submit();
    expect(admin.createBooking).toHaveBeenCalledOnceWith({
      userId: null,
      newGuest: { fullName: 'Walk In', email: 'walk.in@example.com', phoneNumber: '0300' },
      roomID: 20, checkInDate: '2027-01-10', checkOutDate: '2027-01-12', status: BookingStatus.Pending,
    });
  });

  it('shows the server reason and re-checks rooms when the room was just taken', () => {
    admin.createBooking.and.returnValue(throwError(() => ({ status: 409, error: { detail: 'Room is already booked for the selected dates.' } })));
    form.userId = 2;
    pickDates('2027-01-10', '2027-01-13');
    form.roomId = 10;
    admin.getAvailableRooms.calls.reset();
    form.submit();
    expect(form.error).toBe('Room is already booked for the selected dates.');
    expect(admin.getAvailableRooms).toHaveBeenCalledTimes(1);
    expect(form.saving).toBeFalse();
  });
});
