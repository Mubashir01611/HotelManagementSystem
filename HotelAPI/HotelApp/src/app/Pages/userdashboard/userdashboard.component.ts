import { Component, OnInit } from '@angular/core';
import { AppserviceService } from '../service/appservice.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';

@Component({
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
  ],
  selector: 'app-userdashboard',
  templateUrl: './userdashboard.component.html',
  styleUrl: './userdashboard.component.css'
})
export class UserdashboardComponent implements OnInit {
  bookings: any[] = [];

  constructor(private appservice: AppserviceService) {}

  ngOnInit() {
    const token = localStorage.getItem('token');
    let userName = '';
    if (token) {
      const payload = JSON.parse(atob(token.split('.')[1]));
      userName = payload.unique_name || payload.name || '';
    }

    if (userName) {
      this.appservice.getBookingByName(userName).subscribe({
        next: (data: any) => {
          this.bookings = data?.$values || [];
        },
        error: err => {
          this.bookings = [];
          console.error('Failed to load bookings:', err);
        }
      });
    }
  }
}
