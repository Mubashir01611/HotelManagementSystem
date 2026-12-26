import { Component, OnInit } from '@angular/core';
import { AppserviceService } from '../_service/appservice.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faBed, faEnvelope, faTriangleExclamation } from '@fortawesome/free-solid-svg-icons';
import { LoaderService } from '../_service/loader.service';
import { AuthServiceService } from '../_service/auth-service.service';
import { apiError, BookingStatus, bookingStatusNames, bookingStatusTones } from '../_service/admin.service';
import { HOTEL_CONTACT_EMAIL, hotelMailto } from '../../shared/hotel-contact';

@Component({
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    FontAwesomeModule,
  ],
  standalone: true,
  selector: 'app-userdashboard',
  templateUrl: './userdashboard.component.html',
  styleUrls: ['./userdashboard.component.css']
})
export class UserdashboardComponent implements OnInit {
  roomTypeMap: { [key: number]: string } = {
    0: 'Single',
    1: 'Double',
    2: 'Suite'
  };

  statusNames = bookingStatusNames;
  statusTones = bookingStatusTones;
  bed = faBed;
  mail = faEnvelope;
  warn = faTriangleExclamation;
  bookings: any[] = [];
  showCancelled = false;

  get cancelledCount(): number {
    return this.bookings.filter(b => b.status === BookingStatus.Cancelled).length;
  }

  get visibleBookings(): any[] {
    return this.showCancelled ? this.bookings : this.bookings.filter(b => b.status !== BookingStatus.Cancelled);
  }

  // Guests cannot change or cancel bookings themselves; they email the hotel.
  readonly contactEmail = HOTEL_CONTACT_EMAIL;
  readonly contactLink = hotelMailto('Booking change request');

  constructor(
    private appservice: AppserviceService,
    private loaderService: LoaderService,
    private authService: AuthServiceService,
  ) { }

  // Exactly one of these states is shown: loading, loadError, the bookings table, or the empty state.
  loaded = false;
  loadError = '';

  ngOnInit() {
    if (this.authService.getUserPayload()) {
      this.loadBookings();
    }
  }

  loadBookings() {
    this.loaded = false;
    this.loadError = '';
    this.loaderService.show();
    this.appservice.getMyBookings().subscribe({
      next: (data: any) => {
        this.bookings = Array.isArray(data) ? data : (data?.$values || []);
        this.loaded = true;
        this.loaderService.hide();
      },
      error: err => {
        this.bookings = [];
        this.loaderService.hide();
        // A 401 means the session expired; the auth interceptor already sent the user to sign in.
        if (err?.status === 401) return;
        this.loadError = apiError(err, 'Something went wrong on our side. Please try again in a moment.');
        this.loaded = true;
      }
    });
  }
}
