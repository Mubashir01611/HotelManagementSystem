import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HeaderComponent } from '../header/header.component';
import { SidebarComponent } from '../sidebar/sidebar.component';

@Component({
  selector: 'app-admin-layout',
  imports: [RouterOutlet, HeaderComponent, SidebarComponent],
  template: `
    <div class="mh-admin adm-shell" [class.is-nav-open]="sidebarOpen">
      <app-sidebar (navigated)="sidebarOpen = false"></app-sidebar>
      <div class="adm-overlay" (click)="sidebarOpen = false"></div>
      <div class="adm-main">
        <app-header (toggleSidebar)="sidebarOpen = !sidebarOpen"></app-header>
        <main class="adm-content">
          <router-outlet></router-outlet>
        </main>
      </div>
    </div>
  `
})
export class AdminLayoutComponent {
  sidebarOpen = false;
}
