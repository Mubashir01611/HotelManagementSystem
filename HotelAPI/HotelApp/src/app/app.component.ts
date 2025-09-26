import { CommonModule } from '@angular/common';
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
 
  }


