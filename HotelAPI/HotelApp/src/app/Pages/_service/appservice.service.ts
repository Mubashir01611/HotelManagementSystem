import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class AppserviceService {
  private apiEndpoint = environment.apiUrl;

  constructor(private http: HttpClient) { }

  booking(bookingObject: any) {
    return this.http.post(this.apiEndpoint + 'Booking/AddBooking', bookingObject);
  }
 
  getAllRooms() {
    return this.http.get<any[]>(this.apiEndpoint + 'Room/GetRooms');
  }

  // One entry per room type with how many of its rooms are free; dates are optional (defaults to tonight).
  getRoomCategories(checkIn?: string, checkOut?: string) {
    const params: { [key: string]: string } = {};
    if (checkIn && checkOut) { params['checkIn'] = checkIn; params['checkOut'] = checkOut; }
    return this.http.get<any>(this.apiEndpoint + 'Room/Categories', { params });
  }

  getAvailableRooms(checkIn: string, checkOut: string) {
    return this.http.get<any>(this.apiEndpoint + 'Room/Available', { params: { checkIn, checkOut } });
  }

  getMyBookings() {
    return this.http.get<any>(this.apiEndpoint + 'Booking/MyBookings');
  }

  updateBooking(bookingId: number, bookingObject: any) {
    return this.http.put(this.apiEndpoint + 'Booking/UpdateBooking/' + bookingId, bookingObject);
  }

  deleteBooking(bookingIntegerId: number) {
    return this.http.delete(this.apiEndpoint + 'Booking/DeleteBooking/' + bookingIntegerId, { responseType: 'text' });

//    return this.http.delete(this.apiEndpoint + 'Booking/DeleteBooking?id='+bookingId);
  }

bookingDetail (bookingID :number){
return this.http.get<any>(this.apiEndpoint + 'Booking/BookingDetail/'+bookingID);
}

}
