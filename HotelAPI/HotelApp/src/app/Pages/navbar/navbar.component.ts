import { CommonModule } from '@angular/common';
import { Component, Inject, OnInit, PLATFORM_ID } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { isPlatformBrowser } from '@angular/common';

@Component({
  selector: 'app-navbar',
  imports: [
    CommonModule,
    RouterModule
  ],
  standalone: true,
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css'
})
export class NavbarComponent implements OnInit {
  isLoggedIn = false;

  constructor(
    private router: Router,
    @Inject(PLATFORM_ID) private platformId: Object
  ) { }

  ngOnInit() {
     if (isPlatformBrowser(this.platformId)) {
    const token = localStorage.getItem('token');
    console.log("Token from localStorage:", token);
    this.isLoggedIn = !!token && token !== 'null' && token !== 'undefined' && token.trim() !== '';
  }
  }

  logout() {
    if (isPlatformBrowser(this.platformId)) {
      localStorage.removeItem('token');
//          this.isLoggedIn = !!token && token !== 'null' && token !== 'undefined' && token.trim() !== '';
      this.isLoggedIn = false;

    }
    this.router.navigate(['/home']);
  }
}