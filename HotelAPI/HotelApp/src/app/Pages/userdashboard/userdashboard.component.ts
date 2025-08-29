import { Component, ElementRef, model, NgModule, OnInit, viewChild } from '@angular/core';
import { AppserviceService } from '../service/appservice.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faTrash, faEdit, faTurkishLiraSign } from '@fortawesome/free-solid-svg-icons';
import { debug } from 'node:console';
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

  updatedBookingModel: any = {
    roomNumber: "",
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
  pricePerNight: number = 0;
  calculatedAmount: number = 0;
  bookingSuccess: boolean = false;

  constructor(
   private route: ActivatedRoute,
      private appservice: AppserviceService,
      private router: Router
  ) { }

  ngOnInit() {
    const token = localStorage.getItem('token');
    let userName = '';

    if (token) {
          const payload = JSON.parse(atob(token.split('.')[1]));
     userName= payload.unique_name || payload.name || '';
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
  dateError: string = '';
  calculateAmount() {
    const checkIn = new Date(this.bookingModel.checkInDate);
    const checkOut = new Date(this.bookingModel.checkOutDate);
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    // Reset error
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

  showModal = false;

  closeModal() {
    this.showModal = false;
  }
  DeleteMyBooking(bookingIntegerId: number) {
    debugger;

    this.appservice.deleteBooking(bookingIntegerId).subscribe({
      next: (data: any) => {          
        if(data==="Deleted"){
          alert("Booking deleted successfully.");
          // Remove the deleted booking from the array
        }
        else{
          alert("Failed to delete booking.");
        }
      }
      
    });
    window.location.reload(); // This will reload the entire page

  }
  selectedBooking: any = null;
  BookingDetail(id: number) {
    debugger;
    this.appservice.bookingDetail(id).subscribe({
      next: (data: any) => {
        console.log("Booking Detail:", data);
        data.roomType = this.roomTypeMap[data.roomType];
        data.roomNumber = data.roomNumber ? data.roomNumber : '';
        data.totalAmount = data.totalAmount ? data.totalAmount : 0;
        data.checkInDate = data.checkInDate ? data.checkInDate.substring(0, 10) : '';
        data.checkOutDate = data.checkOutDate ? data.checkOutDate.substring(0, 10) : '';
        this.selectedBooking = data;
        this.showModal = true;
      }

    });
  }
}
