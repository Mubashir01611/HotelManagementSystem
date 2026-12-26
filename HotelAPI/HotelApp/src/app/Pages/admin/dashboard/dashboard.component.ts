import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import {
  IconDefinition, faBed, faClock, faCommentDots, faMoneyBillWave, faPlus, faScrewdriverWrench, faUsers
} from '@fortawesome/free-solid-svg-icons';
import { forkJoin } from 'rxjs';
import {
  AdminBooking, AdminService, apiError, BookingStatus, bookingStatusNames, bookingStatusTones, ComplaintStatus,
  initials, RoomStatus, roomTypeNames
} from '../../_service/admin.service';

interface Stat { label: string; value: string | number; hint?: string; link: string; icon: IconDefinition; tone: string; }

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, RouterModule, FontAwesomeModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  loading = true;
  error = '';
  stats: Stat[] = [];
  arrivals: AdminBooking[] = [];
  departures: AdminBooking[] = [];
  recent: AdminBooking[] = [];
  statusNames = bookingStatusNames;
  statusTones = bookingStatusTones;
  roomTypeNames = roomTypeNames;
  initials = initials;
  readonly faPlus = faPlus;

  get groups() {
    return [
      { title: 'Arriving today', items: this.arrivals, empty: 'No arrivals today.' },
      { title: 'Departing today', items: this.departures, empty: 'No departures today.' },
    ];
  }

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
        const occupancy = openRooms ? Math.round((occupied.size / openRooms) * 100) : 0;

        this.stats = [
          { label: 'Rooms occupied tonight', value: `${occupied.size} / ${openRooms}`, hint: `${occupancy}% occupancy`,
            link: '/admin/booking-record', icon: faBed, tone: 'tone-accent' },
          { label: 'Pending bookings', value: live.filter(b => b.status === BookingStatus.Pending).length, hint: 'Waiting for confirmation',
            link: '/admin/booking-record', icon: faClock, tone: 'tone-warning' },
          { label: 'Booked revenue', value: `PKR ${revenue.toLocaleString()}`, hint: 'All active bookings',
            link: '/admin/booking-record', icon: faMoneyBillWave, tone: 'tone-success' },
          { label: 'Rooms under maintenance', value: rooms.filter(r => r.status === RoomStatus.UnderMaintenance).length, hint: `${rooms.length} rooms in total`,
            link: '/admin/hotel-rooms', icon: faScrewdriverWrench, tone: 'tone-neutral' },
          { label: 'Open complaints', value: complaints.filter(c => c.status !== ComplaintStatus.Resolved).length, hint: 'Pending or in process',
            link: '/admin/complaints', icon: faCommentDots, tone: 'tone-danger' },
          { label: 'Registered users', value: users.length, hint: 'Guests and staff',
            link: '/admin/users', icon: faUsers, tone: 'tone-info' },
        ];
        this.arrivals = live.filter(b => b.checkInDate.slice(0, 10) === today);
        this.departures = live.filter(b => b.checkOutDate.slice(0, 10) === today);
        this.recent = [...bookings].sort((a, b) => b.createdAt.localeCompare(a.createdAt)).slice(0, 5);
        this.loading = false;
      },
      error: err => {
        this.error = apiError(err, 'Could not load dashboard data.');
        this.loading = false;
      }
    });
  }
}
