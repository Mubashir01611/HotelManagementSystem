import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faArrowLeft, faBed } from '@fortawesome/free-solid-svg-icons';
import { AppserviceService } from '../_service/appservice.service';
import { RoomCategoryInfo, roomCategoryInfo } from '../../shared/room-categories';

@Component({
  selector: 'app-booking',
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    FontAwesomeModule,
  ],
  templateUrl: './booking.component.html',
  styleUrl: './booking.component.css'
})
export class BookingComponent {
  bookingModel: any = {
    name: "",
    email: "",
    roomType: "",
    checkInDate: "",
    checkOutDate: "",
    status: 0
  };
  loading = false;

  pricePerNight: number = 0;
  calculatedAmount: number = 0;
  nights = 0;
  bookingSuccess: boolean = false;
  readonly today = new Date().toISOString().slice(0, 10);

  readonly faArrowLeft = faArrowLeft;
  readonly faBed = faBed;

  get hasRoom(): boolean {
    return this.bookingModel.roomType !== '' && this.bookingModel.roomType != null;
  }

  get room(): RoomCategoryInfo {
    return roomCategoryInfo(this.bookingModel.roomType);
  }

  constructor(
    private route: ActivatedRoute,
    private appservice: AppserviceService,
    private router: Router
  ) { }

  ngOnInit() {
    this.loading = true;
    const token = localStorage.getItem('token');
    if (token) {
      const payload = JSON.parse(atob(token.split('.')[1]));
      this.bookingModel.name = payload.unique_name || payload.name || '';
      this.bookingModel.email = payload.email || '';
    }

    // The guest picks a room type; the server assigns a free room of that type when the booking is saved.
    const state = window.history.state;
    if (state && state.category) {
      this.bookingModel.roomType = state.category.roomType;
      this.pricePerNight = state.category.pricePerNight;
      if (state.dates) {
        this.bookingModel.checkInDate = state.dates.checkIn;
        this.bookingModel.checkOutDate = state.dates.checkOut;
        this.calculateAmount();
      }
    } else {
      // Direct navigation (no router state): fall back to query params.
      this.route.queryParams.subscribe(params => {
        this.bookingModel.roomType = params['roomType'] ?? '';
        this.pricePerNight = +params['pricePerNight'] || 0;
      });
    }
    this.loading = false;
  }

  dateError: string = '';

  calculateAmount() {
    const checkIn = new Date(this.bookingModel.checkInDate);
    const checkOut = new Date(this.bookingModel.checkOutDate);
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    this.dateError = '';

    if (!this.bookingModel.checkInDate || !this.bookingModel.checkOutDate) {
      this.calculatedAmount = 0;
      this.nights = 0;
      return;
    }

    if (checkIn < today || checkOut < today) {
      this.dateError = 'Dates cannot be in the past.';
      this.calculatedAmount = 0;
      this.nights = 0;
      return;
    }
    if (checkOut <= checkIn) {
      this.dateError = 'Check-out date must be after check-in date.';
      this.calculatedAmount = 0;
      this.nights = 0;
      return;
    }
    const diffDays = (checkOut.getTime() - checkIn.getTime()) / (1000 * 3600 * 24);
    this.nights = Math.round(diffDays);
    this.calculatedAmount = this.nights * this.pricePerNight;
  }



  onSubmit() {
    this.loading = true;
    this.bookingSuccess = false; // Reset success message

    // Get user ID from token
    const token = localStorage.getItem('token');
    let userId = 0;
    if (token) {
      const payload = JSON.parse(atob(token.split('.')[1]));
      userId = payload.nameid || payload.userId || 0;
    }

    // Build bookingPayload
    const bookingPayload = {
      id: 0,
      userID: userId,
      roomID: 0,
      roomType: Number(this.bookingModel.roomType),
      checkInDate: this.bookingModel.checkInDate,
      checkOutDate: this.bookingModel.checkOutDate,
      status: 0,
      totalAmount: this.calculatedAmount
    };
    this.appservice.booking(bookingPayload).subscribe({
      next: (response: any) => {
        this.loading = false;
        this.bookingSuccess = true; // ✅ Success message shown only after loading stops   
        this.router.navigate(['/userdashboard']);

      },
      error: (error: any) => {
        this.loading = false;
        this.bookingSuccess = false;
        if (error?.error?.detail || error?.error?.message) {
          this.dateError = error.error.detail || error.error.message;
        } else if (error?.status === 409) {
          this.dateError = 'No rooms of this type are available for the selected dates.';
        } else {
          this.dateError = 'Booking failed. Please try again.';
        }
      }
    });
  }
}