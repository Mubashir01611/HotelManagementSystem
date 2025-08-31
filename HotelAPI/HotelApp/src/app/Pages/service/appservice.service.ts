import { Injectable } from '@angular/core';

import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class AppserviceService {
  private apiEndpoint = 'http://localhost:5263/api/';

  constructor(private http: HttpClient) { }

  booking(bookingObject: any) {
    return this.http.post(this.apiEndpoint + 'Booking/AddBooking', bookingObject);
  }
 
  getAllRooms() {
    return this.http.get<any[]>(this.apiEndpoint + 'Room/GetRooms');
  }

  getBookingByName(name: string) {
    debugger;
    return this.http.get<any>('http://localhost:5263/api/Booking/GetBookingByName?name='+name);
  }

  // updateBooking(bookingId: number, bookingObject: any) {
  //   return this.http.put(this.apiEndpoint + 'Booking/UpdateBooking/' + bookingId, bookingObject);
  // }

  deleteBooking(bookingIntegerId: number) {
    debugger;
    return this.http.delete(this.apiEndpoint + 'Booking/DeleteBooking/' + bookingIntegerId);

//    return this.http.delete(this.apiEndpoint + 'Booking/DeleteBooking?id='+bookingId);
  }

bookingDetail (bookingID :number){
  debugger;
return this.http.get<any>(this.apiEndpoint + 'Booking/BookingDetail/'+bookingID);
}
updateBooking(booking: any) {
  return this.http.put('/api/Booking/UpdateBooking', booking); // Adjust URL as per your API
}
}
