import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  template: `
    <h1 style="font-size: 24px; font-weight: 700; margin-bottom: 24px">管理後台</h1>
    <div style="display: grid; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); gap: 16px">
      <a routerLink="/admin/users" class="card" style="text-decoration: none; color: inherit; text-align: center; cursor: pointer">
        <div style="font-size: 36px; margin-bottom: 8px">👥</div>
        <h2 style="font-size: 16px; font-weight: 600">會員管理</h2>
      </a>
      <a routerLink="/admin/groupbuys" class="card" style="text-decoration: none; color: inherit; text-align: center; cursor: pointer">
        <div style="font-size: 36px; margin-bottom: 8px">📦</div>
        <h2 style="font-size: 16px; font-weight: 600">團購管理</h2>
      </a>
    </div>
  `
})
export class AdminDashboardComponent {}
