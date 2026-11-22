import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class BookingHelperService {

  constructor() { }
  bookingModel: any = {
    checkIn: '',
    checkOut: '',
    totalAmount: 0,
  }
  dateError: string = '';
  calculateAmount(checkInDate: Date, checkOutDate: Date, pricePerNight: number) {
    const checkIn = checkInDate;
    const checkOut = checkOutDate;
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    this.dateError = "";

    if (!checkInDate || !checkOutDate) {
      this.bookingModel.totalAmount = 0;
      return;
    }

    if (checkIn < today || checkOut < today) {
      this.dateError = "Dates cannot be in the past.";
      this.bookingModel.totalAmount = 0;
      alert(this.dateError);
      return;
    }

    if (checkOut <= checkIn) {
      this.dateError = "Check-out date must be after check-in date.";
      this.bookingModel.totalAmount = 0;
      return;
    }

    const diffDays = (checkOut.getTime() - checkIn.getTime()) / (1000 * 3600 * 24);
    this.bookingModel.totalAmount = diffDays * pricePerNight;
    return this.bookingModel.totalAmount;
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
}
