import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core'; 
import { FormsModule, NgModel } from '@angular/forms';
import { RouterOutlet } from '@angular/router';
 @Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterOutlet
   ],
    templateUrl: './app.component.html',
  styleUrl: './app.component.css',
 })
export class AppComponent {
  // title = 'HotelApp';
  // room : any ;
  // constructor(private http: HttpClient) {  }
  // ngOnInit(): void {
  //   this.http.get('http://localhost:5263/api/Room/GetRooms').subscribe({
  //     next: response => {
  //       this.room = response;
  //       console.log(this.room);
  //     },
  //     error: error => {
  //       console.error('There was an error!', error);
  //     },
  //     complete: () => {
  //       console.log('Request completed');
  //     }
  //   });
  }


