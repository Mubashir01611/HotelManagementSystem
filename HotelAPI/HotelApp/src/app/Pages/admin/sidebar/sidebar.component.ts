import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import {
  faArrowUpRightFromSquare, faBed, faCalendarCheck, faCommentDots, faGauge, faHotel, faUsers
} from '@fortawesome/free-solid-svg-icons';

@Component({
  selector: 'app-sidebar',
  imports: [CommonModule, RouterModule, FontAwesomeModule],
  host: { style: 'display: contents' },
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css'
})
export class SidebarComponent {
  @Output() navigated = new EventEmitter<void>();

  readonly faHotel = faHotel;
  readonly faExternal = faArrowUpRightFromSquare;

  links = [
    { label: 'Overview', path: '/admin', icon: faGauge, exact: true },
    { label: 'Rooms', path: '/admin/hotel-rooms', icon: faBed, exact: false },
    { label: 'Bookings', path: '/admin/booking-record', icon: faCalendarCheck, exact: false },
    { label: 'Complaints', path: '/admin/complaints', icon: faCommentDots, exact: false },
    { label: 'Users', path: '/admin/users', icon: faUsers, exact: false },
  ];
}
