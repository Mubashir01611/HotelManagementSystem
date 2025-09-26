import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from 'express';
import { RouterModule, Routes } from '@angular/router';
import { DashboardComponent } from './dashboard/dashboard.component';
import { HotelRoomsComponent } from './hotel-rooms/hotel-rooms.component';
import { BookingRecordComponent } from './booking-record/booking-record.component';
import { ComplaintsComponent } from './complaints/complaints.component';
import { UsersComponent } from './users/users.component';

const routes : Routes=[
  {path: '' , component: DashboardComponent},
  {path: 'hotel-rooms' , component: HotelRoomsComponent},
  {path: 'booking-record' , component: BookingRecordComponent},
  {path: 'complaints' , component: ComplaintsComponent},
  {path: 'users' , component: UsersComponent},
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminRoutingModule { }
