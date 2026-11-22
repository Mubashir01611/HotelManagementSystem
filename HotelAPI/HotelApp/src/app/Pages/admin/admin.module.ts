import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { BookingRecordComponent } from './booking-record/booking-record.component';
import { ComplaintsComponent } from './complaints/complaints.component';
import { DashboardComponent } from './dashboard/dashboard.component';
import { HotelRoomsComponent } from './hotel-rooms/hotel-rooms.component';
import { UsersComponent } from './users/users.component';
import { AdminRoutingModule } from './admin-routing.module';

@NgModule({
  declarations: [],
  imports: [
    AdminLayoutComponent,
    DashboardComponent,
    HotelRoomsComponent,
    BookingRecordComponent,
    ComplaintsComponent,
    UsersComponent,
    CommonModule,
    AdminRoutingModule
  ]
})
export class AdminModule { }
