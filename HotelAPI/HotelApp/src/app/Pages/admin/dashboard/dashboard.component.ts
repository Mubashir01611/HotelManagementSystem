import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { forkJoin } from 'rxjs';
import {
  AdminBooking, AdminService, apiError, BookingStatus, bookingStatusNames, ComplaintStatus, RoomStatus
} from '../../_service/admin.service';

interface Stat { label: string; value: string | number; link: string; }

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  loading = true;
  error = '';
  stats: Stat[] = [];
  arrivals: AdminBooking[] = [];
  departures: AdminBooking[] = [];
  statusNames = bookingStatusNames;

  constructor(private admin: AdminService) { }

  ngOnInit() {
    forkJoin({
      rooms: this.admin.getRooms(),
      bookings: this.admin.getBookings(),
      complaints: this.admin.getComplaints(),
      users: this.admin.getUsers(),
    }).subscribe({
      next: ({ rooms, bookings, complaints, users }) => {
        const today = new Date().toLocaleDateString('en-CA');
        const live = bookings.filter(b => b.status !== BookingStatus.Cancelled);
        const occupied = new Set(live
          .filter(b => b.checkInDate.slice(0, 10) <= today && today < b.checkOutDate.slice(0, 10))
          .map(b => b.roomID));
        const openRooms = rooms.filter(r => r.status === RoomStatus.Available).length;
        const revenue = live.reduce((sum, b) => sum + (b.totalAmount ?? 0), 0);

        this.stats = [
          { label: 'Rooms occupied tonight', value: `${occupied.size} / ${openRooms}`, link: '/admin/booking-record' },
          { label: 'Pending bookings', value: live.filter(b => b.status === BookingStatus.Pending).length, link: '/admin/booking-record' },
          { label: 'Rooms under maintenance', value: rooms.filter(r => r.status === RoomStatus.UnderMaintenance).length, link: '/admin/hotel-rooms' },
          { label: 'Open complaints', value: complaints.filter(c => c.status !== ComplaintStatus.Resolved).length, link: '/admin/complaints' },
          { label: 'Booked revenue (PKR)', value: revenue.toLocaleString(), link: '/admin/booking-record' },
          { label: 'Registered users', value: users.length, link: '/admin/users' },
        ];
        this.arrivals = live.filter(b => b.checkInDate.slice(0, 10) === today);
        this.departures = live.filter(b => b.checkOutDate.slice(0, 10) === today);
        this.loading = false;
      },
      error: err => {
        this.error = apiError(err, 'Could not load dashboard data.');
        this.loading = false;
      }
    });
  }
}
