import { CommonModule } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  AdminRoom, AdminService, AdminUser, apiError, BookingStatus, roomTypeNames
} from '../../../_service/admin.service';

@Component({
  selector: 'app-new-booking-form',
  imports: [CommonModule, FormsModule],
  templateUrl: './new-booking-form.component.html'
})
export class NewBookingFormComponent implements OnInit {
  @Output() created = new EventEmitter<{ bookingId: number; guestName: string }>();
  @Output() cancelled = new EventEmitter<void>();

  guestMode: 'existing' | 'new' = 'existing';
  guests: AdminUser[] = [];
  guestSearch = '';
  userId: number | null = null;
  newGuest = { fullName: '', email: '', phoneNumber: '' };

  checkIn = '';
  checkOut = '';
  rooms: AdminRoom[] = [];
  roomsSearched = false;
  searchingRooms = false;
  roomId: number | null = null;
  status: BookingStatus = BookingStatus.Confirmed;

  saving = false;
  error = '';
  today = new Date().toLocaleDateString('en-CA');
  roomTypeNames = roomTypeNames;
  BookingStatus = BookingStatus;

  constructor(private admin: AdminService) { }

  ngOnInit() {
    this.admin.getUsers().subscribe({
      next: users => this.guests = users
        .filter(u => u.role !== 0)
        .sort((a, b) => a.fullName.localeCompare(b.fullName)),
      error: err => this.error = apiError(err, 'Could not load guests.')
    });
  }

  get matchingGuests(): AdminUser[] {
    const term = this.guestSearch.trim().toLowerCase();
    return term
      ? this.guests.filter(u => u.fullName.toLowerCase().includes(term) || u.email.toLowerCase().includes(term))
      : this.guests;
  }

  get selectedRoom(): AdminRoom | undefined {
    return this.rooms.find(r => r.id === this.roomId);
  }

  get nights(): number {
    if (!this.checkIn || !this.checkOut) return 0;
    return Math.max(0, Math.round((Date.parse(this.checkOut) - Date.parse(this.checkIn)) / 86_400_000));
  }

  get total(): number {
    return this.nights * (this.selectedRoom?.pricePerNight ?? 0);
  }

  get guestReady(): boolean {
    if (this.guestMode === 'existing') return this.userId !== null;
    const g = this.newGuest;
    return g.fullName.trim().length > 0 && /^\S+@\S+\.\S+$/.test(g.email.trim());
  }

  get canSubmit(): boolean {
    return this.guestReady && this.roomId !== null && this.nights > 0 && !this.saving;
  }

  onDatesChanged() {
    this.rooms = [];
    this.roomId = null;
    this.roomsSearched = false;
    if (this.nights > 0) this.findRooms();
  }

  findRooms(clearError = true) {
    if (clearError) this.error = '';
    this.searchingRooms = true;
    this.admin.getAvailableRooms(this.checkIn, this.checkOut).subscribe({
      next: rooms => {
        this.rooms = rooms.sort((a, b) => a.roomNumber.localeCompare(b.roomNumber, undefined, { numeric: true }));
        this.roomsSearched = true;
        this.searchingRooms = false;
      },
      error: err => {
        this.searchingRooms = false;
        this.error = apiError(err, 'Could not search rooms.');
      }
    });
  }

  submit() {
    if (!this.canSubmit) return;
    this.error = '';
    this.saving = true;
    const isNew = this.guestMode === 'new';
    const guestName = isNew
      ? this.newGuest.fullName.trim()
      : this.guests.find(u => u.id === this.userId)?.fullName ?? 'guest';

    this.admin.createBooking({
      userId: isNew ? null : this.userId,
      newGuest: isNew ? { ...this.newGuest, fullName: this.newGuest.fullName.trim(), email: this.newGuest.email.trim() } : null,
      roomID: this.roomId!,
      checkInDate: this.checkIn,
      checkOutDate: this.checkOut,
      status: this.status,
    }).subscribe({
      next: booking => {
        this.saving = false;
        this.created.emit({ bookingId: booking.bookingIntegerId, guestName });
      },
      error: err => {
        this.saving = false;
        this.error = apiError(err, 'Could not create the booking.');
        if (err?.status === 409) this.findRooms(false);
      }
    });
  }
}
