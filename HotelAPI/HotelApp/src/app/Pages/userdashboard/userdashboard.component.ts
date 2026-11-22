import { Component, OnInit } from '@angular/core';
import { AppserviceService } from '../_service/appservice.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faTrash, faEdit } from '@fortawesome/free-solid-svg-icons';
import { LoaderService } from '../_service/loader.service';
import { BookingHelperService } from '../_service/bookin-helper-service.service';
import { AuthServiceService } from '../_service/auth-service.service';
import { bookingStatusNames } from '../_service/admin.service';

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

  statusNames = bookingStatusNames;
  trash = faTrash;
  edit = faEdit;
  isLoading: boolean = false;
  bookings: any[] = [];

  selectedRoomId: number = 0;
  roomNumber: string = '';
  calculatedAmount: number = 0;
  bookingSuccess: boolean = false;

  constructor(
    private appservice: AppserviceService,
    private loaderService: LoaderService,
    private authService: AuthServiceService,
    private bookingHelperService: BookingHelperService,
  ) { }

  ngOnInit() {
    const payload = this.authService.getUserPayload();
    if (payload) {
      this.bookingModel.email = payload.email || '';
      this.loaderService.show();
      this.appservice.getMyBookings().subscribe({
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
    }
  }

  showModal = false;

  closeModal() {
    this.showModal = false;
  }

  DeleteMyBooking(bookingIntegerId: number) {
    this.appservice.deleteBooking(bookingIntegerId).subscribe({
      next: (data: any) => {
        // Update bookings array instead of reload
        this.bookings = this.bookings.filter(b => b.bookingIntegerId !== bookingIntegerId);
        alert("Booking deleted successfully.");
      },
      error: (err: any) => {
        alert("Failed to delete booking.");
        console.error(err);
      }
    });
  }

  selectedBooking: any = null;

  BookingDetail(id: number) {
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

  calculateAmount() {
    if (this.selectedBooking && this.selectedBooking.checkInDate && this.selectedBooking.checkOutDate) {
      const checkIn = new Date(this.selectedBooking.checkInDate);
      const checkOut = new Date(this.selectedBooking.checkOutDate);
      const price = this.selectedBooking.pricePerNight || 0;

      const totalAmount = this.bookingHelperService.calculateAmount(checkIn, checkOut, price);
      if (totalAmount !== undefined) {
        this.selectedBooking.totalAmount = totalAmount;
      }
    }
  }
}
