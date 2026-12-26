import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';

export enum RoomStatus { Available = 0, Booked = 1, UnderMaintenance = 2 }
export enum BookingStatus { Pending = 0, Confirmed = 1, CheckedIn = 2, CheckedOut = 3, Cancelled = 4 }
export enum ComplaintStatus { Pending = 0, Resolved = 1, InProcess = 2 }

export const roomTypeNames = ['Single', 'Double', 'Suite'];
export const bookingStatusNames = ['Pending', 'Confirmed', 'Checked in', 'Checked out', 'Cancelled'];
export const complaintStatusNames = ['Pending', 'Resolved', 'In process'];

// Colour tone (a .tone-* class in styles.css) for each status, indexed like the names above.
export const bookingStatusTones = ['tone-warning', 'tone-info', 'tone-success', 'tone-neutral', 'tone-danger'];
export const complaintStatusTones = ['tone-warning', 'tone-success', 'tone-info'];
export const roleNames = ['Admin', 'Receptionist', 'Customer'];
export const roleTones = ['tone-violet', 'tone-info', 'tone-neutral'];

/** Up to two initials for an avatar, e.g. "Sara Ahmed" -> "SA". */
export function initials(name: string | null | undefined): string {
  const parts = (name ?? '').trim().split(/\s+/).filter(Boolean);
  return ((parts[0]?.[0] ?? '') + (parts.length > 1 ? parts[parts.length - 1][0] : '')).toUpperCase() || '?';
}

export interface AdminRoom {
  id: number;
  roomNumber: string;
  roomType: number;
  pricePerNight: number;
  status: RoomStatus;
  roomDetails: string;
}

export interface AdminBooking {
  bookingIntegerId: number;
  userID: number;
  guestName: string;
  guestEmail: string;
  guestDeleted: boolean;
  createdByUserId: number | null;
  createdByName: string | null;
  roomID: number;
  roomNumber: string;
  roomType: number;
  checkInDate: string;
  checkOutDate: string;
  status: BookingStatus;
  totalAmount: number | null;
  createdAt: string;
}

export interface NewGuest {
  fullName: string;
  email: string;
  phoneNumber: string;
}

export interface AdminCreateBooking {
  userId: number | null;
  newGuest: NewGuest | null;
  roomID: number;
  checkInDate: string;
  checkOutDate: string;
  status: BookingStatus;
}

export interface AdminUser {
  id: number;
  fullName: string;
  email: string;
  role: number;
  phoneNumber: string;
  createdAt: string;
  isDeleted: boolean;
  deletedAt: string | null;
}

export interface AdminComplaint {
  complaintID: number;
  userID: number;
  bookingID: number | null;
  complaintText: string;
  status: ComplaintStatus;
  createdAt: string;
}

// The API serializes with ReferenceHandler.Preserve, so collections arrive as { $values: [...] }.
const values = <T>(source: Observable<any>): Observable<T[]> => source.pipe(map(r => (r?.$values ?? r ?? []) as T[]));

@Injectable({ providedIn: 'root' })
export class AdminService {
  private api = environment.apiUrl;

  constructor(private http: HttpClient) { }

  getRooms() { return values<AdminRoom>(this.http.get(this.api + 'Room/GetRooms')); }
  addRoom(room: Omit<AdminRoom, 'id'>) { return this.http.post(this.api + 'Room/AddRoom', room); }
  updateRoom(room: AdminRoom) {
    return this.http.post(this.api + 'Room/UpdateRoom', room, { params: { id: room.id }, responseType: 'text' });
  }
  deleteRoom(id: number) { return this.http.delete(this.api + 'Room/DeleteRoom', { params: { id }, responseType: 'text' }); }

  getBookings() { return values<AdminBooking>(this.http.get(this.api + 'Booking/GetBooking')); }
  getAvailableRooms(checkIn: string, checkOut: string) {
    return values<AdminRoom>(this.http.get(this.api + 'Room/Available', { params: { checkIn, checkOut } }));
  }
  createBooking(booking: AdminCreateBooking) {
    return this.http.post<{ bookingIntegerId: number }>(this.api + 'Booking/AdminCreate', booking);
  }
  updateBookingStatus(id: number, status: BookingStatus) {
    return this.http.put<AdminBooking>(this.api + 'Booking/UpdateStatus/' + id, { status });
  }

  getUsers(includeDeleted = false) {
    return values<AdminUser>(this.http.get(this.api + 'User/GetUsers', { params: { includeDeleted } }));
  }
  deleteUser(id: number) { return this.http.delete(this.api + 'User/DeleteUser', { params: { id }, responseType: 'text' }); }
  deleteUsers(ids: number[]) { return this.http.post<{ deleted: number }>(this.api + 'User/DeleteUsers', { ids }); }
  restoreUser(id: number) { return this.http.put(this.api + 'User/RestoreUser', null, { params: { id }, responseType: 'text' }); }

  getComplaints() { return values<AdminComplaint>(this.http.get(this.api + 'Complaint/GetComplaint')); }
  updateComplaint(c: AdminComplaint) {
    return this.http.put(this.api + 'Complaint/UpdateComplaint', c, { params: { id: c.complaintID } });
  }
  deleteComplaint(id: number) { return this.http.delete(this.api + 'Complaint/DeleteComplaint', { params: { id }, responseType: 'text' }); }
}

export function apiError(err: any, fallback: string): string {
  return err?.error?.detail || (typeof err?.error === 'string' ? err.error : '') || fallback;
}
