import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  AdminBooking, AdminService, apiError, BookingStatus, bookingStatusNames, roomTypeNames
} from '../../_service/admin.service';

@Component({
  selector: 'app-booking-record',
  imports: [CommonModule, FormsModule],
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

  constructor(private admin: AdminService) { }

  ngOnInit() {
    this.admin.getBookings().subscribe({
      next: bookings => { this.bookings = bookings; this.loading = false; },
      error: err => { this.error = apiError(err, 'Could not load bookings.'); this.loading = false; }
    });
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

  changeStatus(booking: AdminBooking, status: BookingStatus, select: HTMLSelectElement) {
    this.error = '';
    this.admin.updateBookingStatus(booking.bookingIntegerId, status).subscribe({
      next: updated => booking.status = updated.status,
      error: err => {
        select.value = String(booking.status);
        this.error = apiError(err, 'Could not change the booking status.');
      }
    });
  }
}
