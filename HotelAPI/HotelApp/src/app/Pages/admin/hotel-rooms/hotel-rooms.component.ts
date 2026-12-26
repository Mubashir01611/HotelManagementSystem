import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faPen, faPlus, faRotateLeft, faTrash, faWrench } from '@fortawesome/free-solid-svg-icons';
import { AdminRoom, AdminService, apiError, RoomStatus, roomTypeNames } from '../../_service/admin.service';
import { DialogService } from '../../../shared/dialog/dialog.service';

type RoomForm = Omit<AdminRoom, 'id'> & { id: number | null };

@Component({
  selector: 'app-hotel-rooms',
  imports: [CommonModule, FormsModule, FontAwesomeModule],
  templateUrl: './hotel-rooms.component.html',
  styleUrl: './hotel-rooms.component.css'
})
export class HotelRoomsComponent implements OnInit {
  rooms: AdminRoom[] = [];
  loading = true;
  saving = false;
  error = '';
  form: RoomForm | null = null;
  roomTypeNames = roomTypeNames;
  RoomStatus = RoomStatus;
  readonly faPen = faPen;
  readonly faPlus = faPlus;
  readonly faRotateLeft = faRotateLeft;
  readonly faTrash = faTrash;
  readonly faWrench = faWrench;

  get openCount() { return this.rooms.filter(r => r.status === RoomStatus.Available).length; }
  get maintenanceCount() { return this.rooms.filter(r => r.status === RoomStatus.UnderMaintenance).length; }

  constructor(private admin: AdminService, private dialog: DialogService) { }

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading = true;
    this.admin.getRooms().subscribe({
      next: rooms => {
        this.rooms = rooms.sort((a, b) => a.roomNumber.localeCompare(b.roomNumber, undefined, { numeric: true }));
        this.loading = false;
      },
      error: err => { this.error = apiError(err, 'Could not load rooms.'); this.loading = false; }
    });
  }

  startAdd() {
    this.error = '';
    this.form = { id: null, roomNumber: '', roomType: 0, pricePerNight: 0, status: RoomStatus.Available, roomDetails: '' };
  }

  startEdit(room: AdminRoom) {
    this.error = '';
    this.form = { ...room };
  }

  save() {
    if (!this.form) return;
    const form = this.form;
    if (!form.roomNumber.trim() || form.pricePerNight <= 0) {
      this.error = 'Room number and a price above zero are required.';
      return;
    }
    this.saving = true;
    const request = form.id === null
      ? this.admin.addRoom({ ...form, roomType: +form.roomType, status: +form.status })
      : this.admin.updateRoom({ ...form, id: form.id, roomType: +form.roomType, status: +form.status });
    request.subscribe({
      next: () => { this.saving = false; this.form = null; this.load(); },
      error: err => { this.saving = false; this.error = apiError(err, 'Could not save the room.'); }
    });
  }

  toggleMaintenance(room: AdminRoom) {
    const status = room.status === RoomStatus.UnderMaintenance ? RoomStatus.Available : RoomStatus.UnderMaintenance;
    this.admin.updateRoom({ ...room, status }).subscribe({
      next: () => room.status = status,
      error: err => this.error = apiError(err, 'Could not change the room status.')
    });
  }

  async remove(room: AdminRoom) {
    const confirmed = await this.dialog.confirm({
      title: `Delete room ${room.roomNumber}?`,
      message: 'This cannot be undone. Rooms that have bookings cannot be deleted; put them under maintenance instead.',
    });
    if (!confirmed) return;
    this.admin.deleteRoom(room.id).subscribe({
      next: () => this.rooms = this.rooms.filter(r => r.id !== room.id),
      error: err => this.error = apiError(err, 'Could not delete the room.')
    });
  }
}
