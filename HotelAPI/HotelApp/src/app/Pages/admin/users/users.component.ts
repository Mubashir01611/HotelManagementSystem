import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faMagnifyingGlass, faRotateLeft, faTrash } from '@fortawesome/free-solid-svg-icons';
import { AdminService, AdminUser, apiError, initials, roleNames, roleTones } from '../../_service/admin.service';
import { AuthServiceService } from '../../_service/auth-service.service';
import { DialogService } from '../../../shared/dialog/dialog.service';

@Component({
  selector: 'app-users',
  imports: [CommonModule, FormsModule, FontAwesomeModule],
  templateUrl: './users.component.html',
  styleUrl: './users.component.css'
})
export class UsersComponent implements OnInit {
  users: AdminUser[] = [];
  loading = true;
  deleting = false;
  error = '';
  search = '';
  showDeleted = false;
  selected = new Set<number>();
  currentUserId: number;
  roleNames = roleNames;
  roleTones = roleTones;
  initials = initials;
  readonly faSearch = faMagnifyingGlass;
  readonly faRotateLeft = faRotateLeft;
  readonly faTrash = faTrash;

  constructor(private admin: AdminService, private dialog: DialogService, auth: AuthServiceService) {
    this.currentUserId = Number(auth.getUserPayload()?.nameid);
  }

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading = true;
    this.selected.clear();
    this.admin.getUsers(this.showDeleted).subscribe({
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

  canSelect(user: AdminUser): boolean {
    return !user.isDeleted && user.id !== this.currentUserId;
  }

  private get selectableVisible(): AdminUser[] {
    return this.visible.filter(u => this.canSelect(u));
  }

  get allVisibleSelected(): boolean {
    const selectable = this.selectableVisible;
    return selectable.length > 0 && selectable.every(u => this.selected.has(u.id));
  }

  get someVisibleSelected(): boolean {
    return !this.allVisibleSelected && this.selectableVisible.some(u => this.selected.has(u.id));
  }

  toggle(user: AdminUser, checked: boolean) {
    if (checked) this.selected.add(user.id);
    else this.selected.delete(user.id);
  }

  toggleAllVisible(checked: boolean) {
    for (const user of this.selectableVisible) {
      if (checked) this.selected.add(user.id);
      else this.selected.delete(user.id);
    }
  }

  clearSelection() {
    this.selected.clear();
  }

  async deleteSelected() {
    const chosen = this.users.filter(u => this.selected.has(u.id));
    if (chosen.length === 0) return;

    const names = chosen.slice(0, 5).map(u => `• ${u.fullName}`).join('\n');
    const more = chosen.length > 5 ? `\n…and ${chosen.length - 5} more` : '';
    const confirmed = await this.dialog.confirm({
      title: `Delete ${chosen.length} user${chosen.length === 1 ? '' : 's'}?`,
      message: `${names}${more}\n\nThey will no longer be able to log in. Their booking history is kept, and you can restore them later from "Show deleted".`,
      confirmText: `Delete ${chosen.length}`,
    });
    if (!confirmed) return;

    this.error = '';
    this.deleting = true;
    this.admin.deleteUsers(chosen.map(u => u.id)).subscribe({
      next: ({ deleted }) => {
        this.deleting = false;
        this.load();
        this.dialog.notify({
          title: 'Users deleted',
          message: `${deleted} user${deleted === 1 ? ' was' : 's were'} deleted.`,
          tone: 'success',
        });
      },
      error: err => {
        this.deleting = false;
        this.error = apiError(err, 'Could not delete the selected users.');
      }
    });
  }

  async remove(user: AdminUser) {
    const confirmed = await this.dialog.confirm({
      title: `Delete ${user.fullName}?`,
      message: 'They will no longer be able to log in. Their booking history is kept, and you can restore them later from "Show deleted".',
    });
    if (!confirmed) return;
    this.error = '';
    this.admin.deleteUser(user.id).subscribe({
      next: () => this.load(),
      error: err => this.error = apiError(err, 'Could not delete the user.')
    });
  }

  restore(user: AdminUser) {
    this.error = '';
    this.admin.restoreUser(user.id).subscribe({
      next: () => this.load(),
      error: err => this.error = apiError(err, 'Could not restore the user.')
    });
  }
}
