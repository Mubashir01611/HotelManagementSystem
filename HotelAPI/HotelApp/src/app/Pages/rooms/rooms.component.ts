import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faCalendar, faCheck, faMagnifyingGlass } from '@fortawesome/free-solid-svg-icons';
import { AppserviceService } from '../_service/appservice.service';
import { AuthServiceService } from '../_service/auth-service.service';
import { RoomCategoryInfo, roomCategoryInfo } from '../../shared/room-categories';

@Component({
  selector: 'app-rooms',
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    FontAwesomeModule,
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

  readonly faCalendar = faCalendar;
  readonly faCheck = faCheck;
  readonly faMagnifyingGlass = faMagnifyingGlass;

  constructor(
    private appservice: AppserviceService,
    private router: Router,
    private route: ActivatedRoute,
    auth: AuthServiceService
  ) {
    this.isAdmin = auth.isLoggedIn() && auth.isAdmin();
  }

  ngOnInit() {
    // The home page search links here with ?checkIn=...&checkOut=...
    const params = this.route.snapshot.queryParamMap;
    const checkIn = params.get('checkIn') || '';
    const checkOut = params.get('checkOut') || '';
    if (checkIn && checkOut && checkOut > checkIn) {
      this.search = { checkIn, checkOut };
      this.loadCategories(checkIn, checkOut);
    } else {
      this.loadCategories();
    }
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

  info(category: any): RoomCategoryInfo {
    return roomCategoryInfo(category.roomType);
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
