import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HeaderComponent } from '../header/header.component';
import { SidebarComponent } from '../sidebar/sidebar.component';

@Component({
  selector: 'app-admin-layout',
  imports: [RouterOutlet, HeaderComponent, SidebarComponent],
  template: `
    <div class="layout-fixed sidebar-expand-lg bg-body-tertiary" [class.sidebar-open]="sidebarOpen">
      <div class="app-wrapper">
        <app-header (toggleSidebar)="sidebarOpen = !sidebarOpen"></app-header>
        <app-sidebar (navigated)="sidebarOpen = false"></app-sidebar>
        <main class="app-main">
          <div class="app-content p-3 p-lg-4">
            <router-outlet></router-outlet>
          </div>
        </main>
        <div class="sidebar-overlay" (click)="sidebarOpen = false"></div>
      </div>
    </div>
  `
})
export class AdminLayoutComponent {
  sidebarOpen = false;
}
