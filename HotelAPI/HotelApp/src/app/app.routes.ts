import { Routes } from '@angular/router';
import { LayoutComponent } from './Pages/layout/layout.component';
import { RoomsComponent } from './Pages/rooms/rooms.component';
import { LoginComponent } from './Pages/login/login.component';
import { RegisterComponent } from './Pages/register/register.component';
import { HomeComponent } from './Pages/home/home.component';
import { BookingComponent } from './Pages/booking/booking.component';
import { authGuard } from './Pages/guards/auth.guard';
import { UserdashboardComponent } from './Pages/userdashboard/userdashboard.component';
import { AdminDashboardComponent } from './Pages/admin-dashboard/admin-dashboard.component';


export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },//The pathMatch: 'full' ensures that this rule only triggers when the entire path is empty—not just a prefix.
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  {
    path: '',
    component: LayoutComponent, // Parent layout
    children:
      [
        { path: 'home', component: HomeComponent },
        { path: 'booking', component: BookingComponent, canActivate: [authGuard] },
        { path: 'room', component: RoomsComponent },
        { path: 'userdashboard', component: UserdashboardComponent, canActivate: [authGuard] },
        {path: 'admin-Dashboard', component:AdminDashboardComponent, canActivate: [authGuard]},
        //   { path: 'dashboard', component: DashboardComponent },
      ]
  }
];
