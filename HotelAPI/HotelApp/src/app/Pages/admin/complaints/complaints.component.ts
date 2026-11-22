import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { AdminComplaint, AdminService, apiError, ComplaintStatus, complaintStatusNames } from '../../_service/admin.service';

@Component({
  selector: 'app-complaints',
  imports: [CommonModule],
  templateUrl: './complaints.component.html',
  styleUrl: './complaints.component.css'
})
export class ComplaintsComponent implements OnInit {
  complaints: AdminComplaint[] = [];
  loading = true;
  error = '';
  statusNames = complaintStatusNames;
  statuses = [ComplaintStatus.Pending, ComplaintStatus.InProcess, ComplaintStatus.Resolved];

  constructor(private admin: AdminService) { }

  ngOnInit() {
    this.admin.getComplaints().subscribe({
      next: complaints => {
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

  remove(complaint: AdminComplaint) {
    if (!confirm('Delete this complaint?')) return;
    this.admin.deleteComplaint(complaint.complaintID).subscribe({
      next: () => this.complaints = this.complaints.filter(c => c.complaintID !== complaint.complaintID),
      error: err => this.error = apiError(err, 'Could not delete the complaint.')
    });
  }
}
