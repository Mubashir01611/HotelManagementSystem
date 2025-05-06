import { Routes } from '@angular/router'; 
import { LayoutComponent } from './Pages/layout/layout.component';
import { RoomsComponent } from './Pages/rooms/rooms.component'; 
import { DashboardComponent } from './Pages/dashboard/dashboard.component';
import { BookingComponent } from './Pages/booking/booking.component'; 
import { LoginComponent } from './Pages/login/login.component';
import { RegisterComponent } from './Pages/register/register.component';
import { NavbarComponent } from './Pages/navbar/navbar.component';
import { HomeComponent } from './Pages/home/home.component';

export const routes: Routes = [

    {
        path: '',
        redirectTo: 'login',
        pathMatch: 'full'
    },
    
    { path: 'login', component: LoginComponent, },
    { path: 'register', component: RegisterComponent,},
   
    {
       path: '',
       component: LayoutComponent, 
       children: 
       [
        {
            path: 'home',
            component : HomeComponent,
        },  
        {
            path: 'dashboard',
            component: DashboardComponent,
        },
        {
            path: 'rooms',	
            component: RoomsComponent,
            
        },
       
        {
            path: 'bookings',
            component: BookingComponent,
        }
       ]
    },
];
