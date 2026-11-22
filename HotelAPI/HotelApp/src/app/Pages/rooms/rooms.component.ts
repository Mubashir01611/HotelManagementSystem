import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AppserviceService } from '../_service/appservice.service';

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
  rooms: any[] = [];
  loading = false;
  error = '';

  constructor(private appservice: AppserviceService, private router: Router) { }

  ngOnInit() {
    this.getAllRooms();
  }
roomImages: { [key: string]: string } = {
  '101': '/assets/room1.jpg',
  '102': '/assets/room4.jpg',
  '103': '/assets/room3.jpg',
  '201': '/assets/room9.jpg',
  '202': '/assets/room2.jpg',
  '203': '/assets/room6.jpg',
  '301': '/assets/room5.jpg',
  '302': '/assets/room7.jpg',
  '303': '/assets/room8.jpg'
};

getRoomImage(room: any): string {
  return this.roomImages[room.roomNumber] || '/assets/default-room.jpg';
}
roomTypeMap: { [key: number]: string } = {
  0: 'Single',
  1: 'Double',
  2: 'Suite'
};
getRoomTypeName(room: any): string {
  return this.roomTypeMap[room.roomType] || 'Unknown';
}
  getAllRooms() {
    this.loading = true;
    this.appservice.getAllRooms().subscribe({
      next: (data: any) => {
              console.log('Rooms API response:', data);

      this.rooms = data.$values || []; // <-- Use $values property
        this.loading = false;
      },
      error: err => {
        this.error = 'Failed to load rooms.';
        this.loading = false;
      }
    });
  }

  bookNow(room: any) {
    this.router.navigate(['/booking'], {
      state: {
        room: {
          id: room.id,
          roomNumber: room.roomNumber,
          roomType: room.roomType,
          pricePerNight: room.pricePerNight
        }
      }
    });
  }
}