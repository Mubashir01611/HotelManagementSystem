import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AppserviceService } from '../_service/appservice.service';
import { AuthServiceService } from '../_service/auth-service.service';

// Static presentation for each room type; the numbers (price, rooms left) come from the API.
interface CategoryInfo { name: string; image: string; tagline: string; features: string[]; }

@Component({
  selector: 'app-rooms',
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
  ],
  templateUrl: './rooms.component.html',
  styleUrl: './rooms.component.css'
})
export class RoomsComponent implements OnInit {
  categories: any[] = [];
  loading = false;
  error = '';
  search = { checkIn: '', checkOut: '' };
  searchedDates: { checkIn: string, checkOut: string } | null = null;
  today = new Date().toISOString().slice(0, 10);

  isAdmin: boolean;

  readonly categoryInfo: { [roomType: number]: CategoryInfo } = {
    0: { name: 'Single Room', image: '/assets/room1.jpg', tagline: 'Cozy and quiet, ideal for solo travelers',
         features: ['Twin bed', 'Work desk', '1 guest'] },
    1: { name: 'Double Room', image: '/assets/room9.jpg', tagline: 'Spacious comfort for couples or friends',
         features: ['Queen or twin beds', 'Balcony options', '2 guests'] },
    2: { name: 'Suite', image: '/assets/room8.jpg', tagline: 'Our most luxurious rooms with a separate living area',
         features: ['King bed', 'Living room', 'Premium amenities'] }
  };

  constructor(private appservice: AppserviceService, private router: Router, auth: AuthServiceService) {
    this.isAdmin = auth.isLoggedIn() && auth.isAdmin();
  }

  ngOnInit() {
    this.loadCategories();
  }

  loadCategories(checkIn?: string, checkOut?: string) {
    this.loading = true;
    this.appservice.getRoomCategories(checkIn, checkOut).subscribe({
      next: (data: any) => {
        this.categories = Array.isArray(data) ? data : (data.$values || []);
        this.searchedDates = checkIn && checkOut ? { checkIn, checkOut } : null;
        this.loading = false;
      },
      error: err => {
        this.error = err?.error?.detail || 'Failed to load rooms.';
        this.loading = false;
      }
    });
  }

  info(category: any): CategoryInfo {
    return this.categoryInfo[category.roomType] ?? { name: 'Room', image: '/assets/default-room.jpg', tagline: '', features: [] };
  }

  isSoldOut(category: any): boolean {
    return category.availableRooms === 0;
  }

  searchAvailable() {
    this.error = '';
    if (!this.search.checkIn || !this.search.checkOut || this.search.checkOut <= this.search.checkIn) {
      this.error = 'Choose a check-out date after the check-in date.';
      return;
    }
    this.loadCategories(this.search.checkIn, this.search.checkOut);
  }

  clearSearch() {
    this.search = { checkIn: '', checkOut: '' };
    this.error = '';
    this.loadCategories();
  }

  bookNow(category: any) {
    if (this.isSoldOut(category)) return;
    this.router.navigate(['/booking'], {
      state: {
        category: {
          roomType: category.roomType,
          pricePerNight: category.pricePerNight
        },
        dates: this.searchedDates
      }
    });
  }
}
