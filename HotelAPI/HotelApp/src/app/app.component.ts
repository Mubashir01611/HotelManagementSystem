import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core'; 
import { FormsModule, NgModel } from '@angular/forms';
import { RouterOutlet } from '@angular/router';
import { LoaderService } from './Pages/_service/loader.service'; 
import { LoaderComponent } from './shared/loader/loader.component';
import { DialogComponent } from './shared/dialog/dialog.component';

 @Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterOutlet,
    LoaderComponent,
    DialogComponent
   ],
    templateUrl: './app.component.html',
  styleUrl: './app.component.css',
 })
 // app.component.ts
 
 export class AppComponent {
   constructor( public loaderService: LoaderService) {}
  isLoading : boolean = true;
  }


