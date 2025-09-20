import { Component, ElementRef, model, NgModule, OnInit, viewChild } from '@angular/core';
import { AppserviceService } from '../_service/appservice.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faTrash, faEdit, faTurkishLiraSign } from '@fortawesome/free-solid-svg-icons';
import { error } from 'node:console';

@Component({
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    FontAwesomeModule
  ],
  standalone: true,
  selector: 'app-userdashboard',
  templateUrl: './userdashboard.component.html',
  styleUrl: './userdashboard.component.css'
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

  bookings: any[] = [];

  selectedRoomId: number = 0;
  roomNumber: string = '';
  // pricePerNight: number = 0;
  calculatedAmount: number = 0;
  bookingSuccess: boolean = false;

  constructor(
    private appservice: AppserviceService,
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
      this.appservice.getBookingByName(userName).subscribe({
        next: (data: any) => {
          console.log("Bookings:", data);
          this.bookings = data?.$values || [];
        },
        error: err => {
          this.bookings = [];
          console.error('Failed to load bookings:', err);
        }
      });
    }


  }
  showModal = false;

  closeModal() {
    this.showModal = false;
  }
  DeleteMyBooking(bookingIntegerId: number) {
    this.appservice.deleteBooking(bookingIntegerId).subscribe({
      next: (data: any) => {
        console.log("Deleted Api Response",data);
        if (data === "Deleted") {
          alert("Booking deleted successfully.");
          // Remove the deleted booking from the array
        } else {
          alert("Failed to delete booking.");
        }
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
    this.appservice.bookingDetail(id).subscribe({
      next: (data: any) => {
        data.checkInDate = data.checkInDate ? data.checkInDate.substring(0, 10) : '';
        data.checkOutDate = data.checkOutDate ? data.checkOutDate.substring(0, 10) : '';
        data.totalAmount = data.totalAmount ? data.totalAmount : 0;
        data.pricePerNight = data.pricePerNight || 0;
        this.selectedBooking = data;
        this.showModal = true;
      }

    });
  }

  dateError: string = '';
calculateAmount() {
  const checkIn = new Date(this.selectedBooking.checkInDate);
  const checkOut = new Date(this.selectedBooking.checkOutDate);
  const today = new Date();
  today.setHours(0, 0, 0, 0);

  this.dateError = "";

  if (!this.selectedBooking.checkInDate || !this.selectedBooking.checkOutDate) {
    this.selectedBooking.totalAmount = 0;
    return;
  }

  if (checkIn < today || checkOut < today) {
    this.dateError = "Dates cannot be in the past.";
    this.selectedBooking.totalAmount = 0;
    return;
  }

  if (checkOut <= checkIn) {
    this.dateError = "Check-out date must be after check-in date.";
    this.selectedBooking.totalAmount = 0;
    return;
  }

  const diffDays = (checkOut.getTime() - checkIn.getTime()) / (1000 * 3600 * 24);
  this.selectedBooking.totalAmount = diffDays * this.selectedBooking.pricePerNight; 
}
  
  validateDates() {
    const checkIn = new Date(this.selectedBooking.checkInDate);
    const checkOut = new Date(this.selectedBooking.checkOutDate);
    if (checkIn >= checkOut) {
      alert('Check-out date must be after check-in date.');
      return false;
    }
    return true;
  }
  saveBooking() {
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
