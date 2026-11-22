import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AdminService, AdminUser, apiError } from '../../_service/admin.service';
import { AuthServiceService } from '../../_service/auth-service.service';

@Component({
  selector: 'app-users',
  imports: [CommonModule, FormsModule],
  templateUrl: './users.component.html',
  styleUrl: './users.component.css'
})
export class UsersComponent implements OnInit {
  users: AdminUser[] = [];
  loading = true;
  error = '';
  search = '';
  currentUserId: number;
  roleNames = ['Admin', 'Receptionist', 'Customer'];

  constructor(private admin: AdminService, auth: AuthServiceService) {
    this.currentUserId = Number(auth.getUserPayload()?.nameid);
  }

  ngOnInit() {
    this.admin.getUsers().subscribe({
      next: users => {
        this.users = users.sort((a, b) => b.createdAt.localeCompare(a.createdAt));
        this.loading = false;
      },
      error: err => { this.error = apiError(err, 'Could not load users.'); this.loading = false; }
    });
  }

  get visible(): AdminUser[] {
    const term = this.search.trim().toLowerCase();
    return term
      ? this.users.filter(u => u.fullName.toLowerCase().includes(term) || u.email.toLowerCase().includes(term))
      : this.users;
  }

  remove(user: AdminUser) {
    if (!confirm(`Delete ${user.fullName}? This cannot be undone.`)) return;
    this.admin.deleteUser(user.id).subscribe({
      next: () => this.users = this.users.filter(u => u.id !== user.id),
      error: err => this.error = apiError(err, 'Could not delete the user.')
    });
  }
}
