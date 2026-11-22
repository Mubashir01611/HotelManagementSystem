import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Route, Router, RouterModule } from '@angular/router';
import { AppserviceService } from '../_service/appservice.service';

@Component({
  selector: 'app-booking',
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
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

  selectedRoomId: number = 0;
  roomNumber: string = '';
  pricePerNight: number = 0;
  calculatedAmount: number = 0;
  bookingSuccess: boolean = false;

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

    // Get room info from navigation state
    const state = window.history.state;
    if (state && state.room) {
      this.selectedRoomId = state.room.id;
      this.roomNumber = state.room.roomNumber;
      this.bookingModel.roomType = state.room.roomType;
      this.pricePerNight = state.room.pricePerNight;
      if (state.dates) {
        this.bookingModel.checkInDate = state.dates.checkIn;
        this.bookingModel.checkOutDate = state.dates.checkOut;
        this.calculateAmount();
      }
    } else {
      // Fallback to query params if state is not available (e.g. on direct navigation)
      this.route.queryParams.subscribe(params => {
        this.selectedRoomId = +params['roomId'] || 0;
        this.roomNumber = params['roomNumber'] || '';
        this.bookingModel.roomType = params['roomType'] || '';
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
      return;
    }

    if (checkIn < today || checkOut < today) {
      this.dateError = 'Dates cannot be in the past.';
      this.calculatedAmount = 0;
      return;
    }
    if (checkOut <= checkIn) {
      this.dateError = 'Check-out date must be after check-in date.';
      this.calculatedAmount = 0;
      return;
    }
    const diffDays = (checkOut.getTime() - checkIn.getTime()) / (1000 * 3600 * 24);
    this.calculatedAmount = diffDays * this.pricePerNight;
  }



  validateDates() {
    const checkIn = new Date(this.bookingModel.checkInDate);
    const checkOut = new Date(this.bookingModel.checkOutDate);
    if (checkIn >= checkOut) {
      alert('Check-out date must be after check-in date.');
      return false;
    }
    return true;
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
      roomID: this.selectedRoomId,
      checkInDate: this.bookingModel.checkInDate,
      checkOutDate: this.bookingModel.checkOutDate,
      status: 0,
      totalAmount: this.calculatedAmount
    };
    debugger;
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
          this.dateError = 'Room is already booked for the selected dates.';
        } else {
          this.dateError = 'Booking failed. Please try again.';
        }
      }
    });
  }
}