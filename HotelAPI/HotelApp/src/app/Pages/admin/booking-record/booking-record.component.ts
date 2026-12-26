import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faMagnifyingGlass, faPlus } from '@fortawesome/free-solid-svg-icons';
import {
  AdminBooking, AdminService, apiError, BookingStatus, bookingStatusNames, bookingStatusTones, initials, roomTypeNames
} from '../../_service/admin.service';
import { DialogService } from '../../../shared/dialog/dialog.service';
import { NewBookingFormComponent } from './new-booking-form/new-booking-form.component';

@Component({
  selector: 'app-booking-record',
  imports: [CommonModule, FormsModule, FontAwesomeModule, NewBookingFormComponent],
  templateUrl: './booking-record.component.html',
  styleUrl: './booking-record.component.css'
})
export class BookingRecordComponent implements OnInit {
  bookings: AdminBooking[] = [];
  loading = true;
  error = '';
  filter: BookingStatus | 'all' = 'all';
  search = '';
  statusNames = bookingStatusNames;
  roomTypeNames = roomTypeNames;
  statuses = bookingStatusNames.map((_, i) => i as BookingStatus);
  showNewBooking = false;
  statusTones = bookingStatusTones;
  initials = initials;
  BookingStatus = BookingStatus;
  readonly faPlus = faPlus;
  readonly faSearch = faMagnifyingGlass;

  constructor(private admin: AdminService, private dialog: DialogService, route: ActivatedRoute) {
    // The dashboard's "New booking" button links here with ?new=1.
    this.showNewBooking = route.snapshot.queryParamMap.get('new') === '1';
  }

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading = true;
    this.admin.getBookings().subscribe({
      next: bookings => { this.bookings = bookings; this.loading = false; },
      error: err => { this.error = apiError(err, 'Could not load bookings.'); this.loading = false; }
    });
  }

  onBookingCreated(result: { bookingId: number; guestName: string }) {
    this.showNewBooking = false;
    this.load();
    this.dialog.notify({
      title: 'Booking created',
      message: `Booking #${result.bookingId} was created for ${result.guestName}.`,
      tone: 'success',
    });
  }

  bookedByStaff(booking: AdminBooking): boolean {
    return booking.createdByUserId !== null && booking.createdByUserId !== booking.userID;
  }

  get visible(): AdminBooking[] {
    const term = this.search.trim().toLowerCase();
    return this.bookings.filter(b =>
      (this.filter === 'all' || b.status === this.filter) &&
      (!term || b.guestName.toLowerCase().includes(term) || b.guestEmail.toLowerCase().includes(term) || b.roomNumber.includes(term)));
  }

  countFor(status: BookingStatus) {
    return this.bookings.filter(b => b.status === status).length;
  }

  async changeStatus(booking: AdminBooking, status: BookingStatus, select: HTMLSelectElement) {
    this.error = '';
    if (status === BookingStatus.Cancelled) {
      const confirmed = await this.dialog.confirm({
        title: `Cancel booking #${booking.bookingIntegerId}?`,
        message: `${booking.guestName}'s stay in room ${booking.roomNumber} will be cancelled and the dates released for other guests.`,
        confirmText: 'Cancel booking',
        cancelText: 'Keep booking',
      });
      if (!confirmed) {
        select.value = String(booking.status);
        return;
      }
    }
    this.admin.updateBookingStatus(booking.bookingIntegerId, status).subscribe({
      next: updated => booking.status = updated.status,
      error: err => {
        select.value = String(booking.status);
        this.error = apiError(err, 'Could not change the booking status.');
      }
    });
  }
}
