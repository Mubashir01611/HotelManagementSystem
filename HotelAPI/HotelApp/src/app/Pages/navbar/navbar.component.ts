import { CommonModule, isPlatformBrowser } from '@angular/common';
import { Component, Inject, OnInit, PLATFORM_ID } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faBars, faHotel, faXmark } from '@fortawesome/free-solid-svg-icons';
import { AuthServiceService } from '../_service/auth-service.service';

@Component({
  selector: 'app-navbar',
  imports: [
    CommonModule,
    RouterModule,
    FontAwesomeModule,
  ],
  standalone: true,
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css'
})
export class NavbarComponent implements OnInit {
  isLoggedIn = false;
  isAdmin = false;
  menuOpen = false;

  readonly faHotel = faHotel;
  readonly faBars = faBars;
  readonly faXmark = faXmark;

  constructor(
    private router: Router,
    private auth: AuthServiceService,
    @Inject(PLATFORM_ID) private platformId: Object
  ) { }

  ngOnInit() {
    if (isPlatformBrowser(this.platformId)) {
      // An expired token counts as signed out, so the menu never offers pages the API would reject.
      this.isLoggedIn = this.auth.isLoggedIn();
      this.isAdmin = this.isLoggedIn && this.auth.isAdmin();
    }
  }

  closeMenu() {
    this.menuOpen = false;
  }

  logout() {
    if (isPlatformBrowser(this.platformId)) {
      localStorage.removeItem('token');
    }
    this.isLoggedIn = false;
    this.isAdmin = false;
    this.closeMenu();
    this.router.navigate(['/home']);
  }
}
