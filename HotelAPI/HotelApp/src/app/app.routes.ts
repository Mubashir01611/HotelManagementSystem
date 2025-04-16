import { Routes } from '@angular/router'; 
import { LayoutComponent } from './Pages/layout/layout.component';
import { RoomsComponent } from './Pages/rooms/rooms.component'; 
import { DashboardComponent } from './Pages/dashboard/dashboard.component';
import { BookingComponent } from './Pages/booking/booking.component'; 
import { LoginComponent } from './Pages/login/login.component';

export const routes: Routes = [

    {
        path: '',
        redirectTo: 'login',
        pathMatch: 'full'
    },
    
    {
        path: 'login',
        component: LoginComponent,
    },
   
    {
       path: '',
       component: LayoutComponent, 
       children: 
       [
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
