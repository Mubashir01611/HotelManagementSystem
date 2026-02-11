import { Component, ElementRef, model, NgModule, OnInit, viewChild } from '@angular/core';
import { AppserviceService } from '../_service/appservice.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faTrash, faEdit, faTurkishLiraSign } from '@fortawesome/free-solid-svg-icons';
import { error } from 'node:console';
import { LoaderService } from '../_service/loader.service';
import { BookinHelperServiceService } from '../_service/bookin-helper-service.service';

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
    bookingModel: any = {
      roomNumber: "",
      roomType: "",
      checkInDate: "",
      checkOutDate: "",
      TotalAmount: 0,
    };
  roomTypeMap: { [key: number]: string } = {
    0: 'Single',
    1: 'Double',
    2: 'Suite'
  };

  trash = faTrash;
  edit = faEdit;
  isLoading: boolean = false;
  bookings: any[] = [];

  selectedRoomId: number = 0;
  roomNumber: string = '';
  // pricePerNight: number = 0;
  calculatedAmount: number = 0;
  bookingSuccess: boolean = false;

  constructor(
    private appservice: AppserviceService,
    private loaderService: LoaderService,
    private bookingHelperService: BookinHelperServiceService,
  ) { }

  ngOnInit() {
    const token = localStorage.getItem('token');
    let userName = '';

    if (token) {
      const payload = JSON.parse(atob(token.split('.')[1]));
      userName = payload.unique_name || payload.name || '';
      this.bookingModel.email = payload.email || '';
    }
    if (userName) {
      debugger;
      this.loaderService.show();
      this.appservice.getBookingByName(userName).subscribe({
        next: (data: any) => {
          console.log("Bookings:", data);
          this.bookings = data?.$values || [];
          this.loaderService.hide();
        },
        error: err => {
          this.bookings = [];
          alert('Failed to load bookings');
          console.error('Failed to load bookings:', err);
          this.loaderService.hide();
        }
      });
      this.isLoading = false;
    }


  }
  showModal = false;

  closeModal() {
    this.showModal = false;
  }
  DeleteMyBooking(bookingIntegerId: number) {
    this.appservice.deleteBooking(bookingIntegerId).subscribe({
      next: (data: any) => {
       
        window.location.reload(); // This will reload the entire page
      },
      error: (err: any) => {
        alert("Failed to delete booking.");
        console.error(err);
      }
    });
  }
  selectedBooking: any = null;
  BookingDetail(id: number) { 
    debugger;
    this.loaderService.show();
    this.appservice.bookingDetail(id).subscribe({
      next: (data: any) => {
        console.log("Booking Detail Data:", data);
        data.checkInDate = data.checkInDate ? data.checkInDate.substring(0, 10) : '';
        data.checkOutDate = data.checkOutDate ? data.checkOutDate.substring(0, 10) : '';
        data.totalAmount = data.totalAmount ? data.totalAmount : 0;
        data.pricePerNight = data.pricePerNight || 0;
        this.selectedBooking = data;
        this.showModal = true;
        this.loaderService.hide();
      }

    });
  }
updateBookingDetail(id: number, model: any) {
  debugger
  this.appservice.updateBooking(id, model).subscribe({
    next: (data: any) => {
      console.log("Updated Booking Data:", data);

      const checkIn = model.checkInDate.substring(0, 10);
      const checkOut = model.checkOutDate.substring(0, 10);

      const totalRent = this.bookingHelperService.calculateAmount(
        new Date(checkIn),
        new Date(checkOut),
        model.pricePerNight
      );

      data.totalAmount = totalRent;
      this.selectedBooking.totalAmount = totalRent;

      // ✅ Update bookings array instead of reload
      const idx = this.bookings.findIndex(b => b.bookingIntegerId === id);
      if (idx !== -1) {
        this.bookings[idx] = { ...this.bookings[idx], ...data };
      }

      this.showModal = false;
      alert("Booking updated successfully.");
    },
    error: (err: any) => {
      alert("Failed to update booking.");
      console.error(err);
    }
  });
}

  dateError: string = '';

  saveBooking() {
    debugger;
    // Validate dates
    if (!this.selectedBooking.checkInDate || !this.selectedBooking.checkOutDate) {
      this.dateError = "Both dates are required.";
      return;
    }
    const checkIn = new Date(this.selectedBooking.checkInDate);
    const checkOut = new Date(this.selectedBooking.checkOutDate);
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    if (checkIn < today || checkOut < today) {
      this.dateError = "Dates cannot be in the past.";
      return;
    }
    if (checkOut <= checkIn) {
      this.dateError = "Check-out date must be after check-in date.";
      return;
    }

    // Prepare only the updated properties
    const updatedBooking = {
      checkInDate: this.selectedBooking.checkInDate,
      checkOutDate: this.selectedBooking.checkOutDate,
      totalAmount: this.selectedBooking.totalAmount
      // Add other fields if you allow editing them
    };

    // Call your update API
    this.appservice.updateBooking(this.selectedBooking.bookingIntegerId, updatedBooking).subscribe({
      next: (data: any) => {
        // Update the booking in the list
        const idx = this.bookings.findIndex(b => b.bookingIntegerId === this.selectedBooking.bookingIntegerId);
        if (idx !== -1) {
          this.bookings[idx] = { ...this.bookings[idx], ...updatedBooking };
        }
        this.showModal = false;
        alert("Booking updated successfully.");
      },
      error: err => {
        this.dateError = "Failed to update booking. Please try again.";
        console.error(err);
      }
    });
  }

}
