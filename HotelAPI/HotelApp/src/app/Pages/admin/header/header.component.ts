import { DatePipe } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faArrowRightFromBracket, faBars } from '@fortawesome/free-solid-svg-icons';
import { AuthServiceService } from '../../_service/auth-service.service';
import { initials } from '../../_service/admin.service';

@Component({
  selector: 'app-header',
  imports: [RouterModule, FontAwesomeModule, DatePipe],
  host: { style: 'display: contents' },
  templateUrl: './header.component.html',
  styleUrl: './header.component.css'
})
export class HeaderComponent {
  @Output() toggleSidebar = new EventEmitter<void>();
  readonly menuIcon = faBars;
  readonly signOutIcon = faArrowRightFromBracket;
  readonly today = new Date();
  readonly name: string;
  readonly avatar: string;

  constructor(private auth: AuthServiceService) {
    const payload = auth.getUserPayload();
    this.name = payload?.unique_name || payload?.name || 'Admin';
    this.avatar = initials(this.name);
  }

  logout() {
    this.auth.logout();
  }
}
