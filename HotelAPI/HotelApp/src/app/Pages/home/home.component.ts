import { CommonModule, isPlatformBrowser } from '@angular/common';
import { Component, Inject, OnInit, PLATFORM_ID } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import {
  IconDefinition, faArrowRight, faBellConcierge, faCheck, faDumbbell, faMagnifyingGlass,
  faPersonSwimming, faSquareParking, faUtensils, faWifi,
} from '@fortawesome/free-solid-svg-icons';
import { AppserviceService } from '../_service/appservice.service';
import { ROOM_CATEGORY_INFO, RoomCategoryInfo } from '../../shared/room-categories';

interface HomeCategory { roomType: number; info: RoomCategoryInfo; price: number | null; }
interface Amenity { icon: IconDefinition; title: string; text: string; }

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    FontAwesomeModule,
  ],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  readonly faArrowRight = faArrowRight;
  readonly faCheck = faCheck;
  readonly faMagnifyingGlass = faMagnifyingGlass;

  readonly today = new Date().toISOString().slice(0, 10);
  search = { checkIn: '', checkOut: '' };
  searchError = '';

  categories: HomeCategory[] = Object.keys(ROOM_CATEGORY_INFO).map(key => ({
    roomType: Number(key),
    info: ROOM_CATEGORY_INFO[Number(key)],
    price: null,
  }));

  readonly amenities: Amenity[] = [
    { icon: faWifi, title: 'Free Wi-Fi', text: 'Fast internet in every room and common area.' },
    { icon: faUtensils, title: 'Restaurant', text: 'Breakfast, lunch and dinner served daily.' },
    { icon: faPersonSwimming, title: 'Outdoor pool', text: 'Unwind by the pool between plans.' },
    { icon: faDumbbell, title: 'Fitness room', text: 'Open from early morning until late.' },
    { icon: faSquareParking, title: 'Free parking', text: 'On-site parking for every guest.' },
    { icon: faBellConcierge, title: '24/7 front desk', text: 'Our team is here whenever you need help.' },
  ];

  constructor(
    private appservice: AppserviceService,
    private router: Router,
    @Inject(PLATFORM_ID) private platformId: Object
  ) { }

  ngOnInit() {
    // Prices come from the API; only fetch them in the browser so prerendering does not depend on it.
    if (!isPlatformBrowser(this.platformId)) return;
    this.appservice.getRoomCategories().subscribe({
      next: (data: any) => {
        const list: any[] = Array.isArray(data) ? data : (data?.$values || []);
        for (const category of this.categories) {
          const match = list.find(c => c.roomType === category.roomType);
          category.price = match?.totalRooms > 0 ? match.pricePerNight : null;
        }
      },
      error: () => { /* Cards still render without prices. */ }
    });
  }

  checkAvailability() {
    this.searchError = '';
    const { checkIn, checkOut } = this.search;
    if (!checkIn && !checkOut) {
      this.router.navigate(['/room']);
      return;
    }
    if (!checkIn || !checkOut || checkOut <= checkIn) {
      this.searchError = 'Choose a check-out date after the check-in date.';
      return;
    }
    this.router.navigate(['/room'], { queryParams: { checkIn, checkOut } });
  }
}
