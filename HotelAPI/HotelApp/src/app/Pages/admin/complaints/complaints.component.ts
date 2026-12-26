import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { catchError, forkJoin, of } from 'rxjs';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faTrash } from '@fortawesome/free-solid-svg-icons';
import { AdminComplaint, AdminService, AdminUser, apiError, ComplaintStatus, complaintStatusNames, complaintStatusTones } from '../../_service/admin.service';
import { DialogService } from '../../../shared/dialog/dialog.service';

@Component({
  selector: 'app-complaints',
  imports: [CommonModule, FontAwesomeModule],
  templateUrl: './complaints.component.html',
  styleUrl: './complaints.component.css'
})
export class ComplaintsComponent implements OnInit {
  complaints: AdminComplaint[] = [];
  loading = true;
  error = '';
  statusNames = complaintStatusNames;
  statuses = [ComplaintStatus.Pending, ComplaintStatus.InProcess, ComplaintStatus.Resolved];
  statusTones = complaintStatusTones;
  ComplaintStatus = ComplaintStatus;
  readonly faTrash = faTrash;

  countFor(status: ComplaintStatus) { return this.complaints.filter(c => c.status === status).length; }

  constructor(private admin: AdminService, private dialog: DialogService) { }

  guestNames = new Map<number, string>();

  ngOnInit() {
    // Guest names are a nice-to-have: if users fail to load, the table falls back to user IDs.
    forkJoin({
      complaints: this.admin.getComplaints(),
      users: this.admin.getUsers(true).pipe(catchError(() => of([] as AdminUser[]))),
    }).subscribe({
      next: ({ complaints, users }) => {
        this.guestNames = new Map(users.map(u => [u.id, u.fullName]));
        this.complaints = complaints.sort((a, b) => b.createdAt.localeCompare(a.createdAt));
        this.loading = false;
      },
      error: err => { this.error = apiError(err, 'Could not load complaints.'); this.loading = false; }
    });
  }

  changeStatus(complaint: AdminComplaint, status: ComplaintStatus, select: HTMLSelectElement) {
    this.error = '';
    this.admin.updateComplaint({ ...complaint, status }).subscribe({
      next: () => complaint.status = status,
      error: err => {
        select.value = String(complaint.status);
        this.error = apiError(err, 'Could not update the complaint.');
      }
    });
  }

  async remove(complaint: AdminComplaint) {
    const confirmed = await this.dialog.confirm({
      title: 'Delete complaint?',
      message: `The complaint on booking #${complaint.bookingID} will be permanently removed.`,
    });
    if (!confirmed) return;
    this.admin.deleteComplaint(complaint.complaintID).subscribe({
      next: () => this.complaints = this.complaints.filter(c => c.complaintID !== complaint.complaintID),
      error: err => this.error = apiError(err, 'Could not delete the complaint.')
    });
  }
}
