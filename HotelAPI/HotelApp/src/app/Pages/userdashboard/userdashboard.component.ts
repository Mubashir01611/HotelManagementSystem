import { Component, OnInit } from '@angular/core';
import { AppserviceService } from '../_service/appservice.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faTrash, faPen, faBed, faTriangleExclamation, faXmark } from '@fortawesome/free-solid-svg-icons';
import { LoaderService } from '../_service/loader.service';
import { BookingHelperService } from '../_service/bookin-helper-service.service';
import { AuthServiceService } from '../_service/auth-service.service';
import { apiError, BookingStatus, bookingStatusNames, bookingStatusTones } from '../_service/admin.service';
import { DialogService } from '../../shared/dialog/dialog.service';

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
  statusTones = bookingStatusTones;
  trash = faTrash;
  edit = faPen;
  close = faXmark;
  bed = faBed;
  warn = faTriangleExclamation;
  isLoading: boolean = false;
  bookings: any[] = [];
  showCancelled = false;

  get cancelledCount(): number {
    return this.bookings.filter(b => b.status === BookingStatus.Cancelled).length;
  }

  get visibleBookings(): any[] {
    return this.showCancelled ? this.bookings : this.bookings.filter(b => b.status !== BookingStatus.Cancelled);
  }

  selectedRoomId: number = 0;
  roomNumber: string = '';
  calculatedAmount: number = 0;
  bookingSuccess: boolean = false;

  constructor(
    private appservice: AppserviceService,
    private loaderService: LoaderService,
    private authService: AuthServiceService,
    private bookingHelperService: BookingHelperService,
    private dialog: DialogService,
  ) { }

  // Exactly one of these states is shown: loading, loadError, the bookings table, or the empty state.
  loaded = false;
  loadError = '';

  ngOnInit() {
    const payload = this.authService.getUserPayload();
    if (payload) {
      this.bookingModel.email = payload.email || '';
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

  showModal = false;

  closeModal() {
    this.showModal = false;
  }

  async DeleteMyBooking(bookingIntegerId: number) {
    const booking = this.bookings.find(b => b.bookingIntegerId === bookingIntegerId);
    const confirmed = await this.dialog.confirm({
      title: 'Cancel this booking?',
      message: booking
        ? `Room ${booking.roomNumber}, ${new Date(booking.checkInDate).toDateString()} to ${new Date(booking.checkOutDate).toDateString()}. This cannot be undone.`
        : 'This cannot be undone.',
      confirmText: 'Cancel booking',
      cancelText: 'Keep booking',
    });
    if (!confirmed) return;

    this.appservice.deleteBooking(bookingIntegerId).subscribe({
      next: () => {
        this.bookings = this.bookings.filter(b => b.bookingIntegerId !== bookingIntegerId);
        this.dialog.notify({ title: 'Booking cancelled', message: 'Your booking has been cancelled.', tone: 'success' });
      },
      error: (err: any) => {
        this.dialog.notify({ title: 'Could not cancel booking', message: apiError(err, 'Please try again.'), tone: 'error' });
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
        this.bookingHelperService.dateError = '';
        this.selectedBooking = data;
        this.showModal = true;
        this.loaderService.hide();
      },
      error: (err: any) => {
        this.loaderService.hide();
        this.dialog.notify({ title: 'Could not open booking', message: apiError(err, 'Please try again.'), tone: 'error' });
      }
    });
  }

  get editDateError(): string {
    return this.bookingHelperService.dateError;
  }

  updateBookingDetail(id: number, model: any) {
    this.appservice.updateBooking(id, model).subscribe({
      next: (data: any) => {
        const idx = this.bookings.findIndex(b => b.bookingIntegerId === id);
        if (idx !== -1) {
          this.bookings[idx] = { ...this.bookings[idx], ...data };
        }
        this.showModal = false;
        this.dialog.notify({ title: 'Booking updated', message: 'Your new dates have been saved.', tone: 'success' });
      },
      error: (err: any) => {
        this.dialog.notify({ title: 'Could not update booking', message: apiError(err, 'Please try again.'), tone: 'error' });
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
