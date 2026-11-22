import { Component, EventEmitter, Output } from '@angular/core';
import { RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faBars } from '@fortawesome/free-solid-svg-icons';
import { AuthServiceService } from '../../_service/auth-service.service';

@Component({
  selector: 'app-header',
  imports: [RouterModule, FontAwesomeModule],
  host: { style: 'display: contents' },
  templateUrl: './header.component.html',
  styleUrl: './header.component.css'
})
export class HeaderComponent {
  @Output() toggleSidebar = new EventEmitter<void>();
  menuIcon = faBars;

  constructor(private auth: AuthServiceService) { }

  logout() {
    this.auth.logout();
  }
}
