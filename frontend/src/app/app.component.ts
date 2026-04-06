import { Component } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from './core/services/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, CommonModule],
  template: `
    <nav class="navbar">
      <div class="container nav-inner">
        <a routerLink="/dashboard" class="brand">🛒 叮叮團購</a>
        <div class="nav-links">
          <a routerLink="/group-buys" routerLinkActive="active">團購列表</a>
          @if (auth.isLoggedIn()) {
            <a routerLink="/dashboard" routerLinkActive="active">總覽</a>
            <a routerLink="/my-orders" routerLinkActive="active">我的訂單</a>
            <a routerLink="/group-buys/create" routerLinkActive="active">發起團購</a>
            @if (auth.isAdmin()) {
              <a routerLink="/admin" routerLinkActive="active">管理後台</a>
            }
            <button class="btn btn-secondary" (click)="auth.logout()">登出</button>
          } @else {
            <a routerLink="/auth/login" class="btn btn-primary">登入</a>
          }
        </div>
      </div>
    </nav>
    <main class="container" style="padding: 24px 16px">
      <router-outlet />
    </main>
  `,
  styles: [`
    .navbar {
      background: white;
      border-bottom: 1px solid #e5e7eb;
      padding: 12px 0;
      position: sticky;
      top: 0;
      z-index: 100;
    }
    .nav-inner {
      display: flex;
      align-items: center;
      justify-content: space-between;
    }
    .brand {
      font-size: 20px;
      font-weight: 700;
      color: #4f46e5;
      text-decoration: none;
    }
    .nav-links {
      display: flex;
      align-items: center;
      gap: 20px;
    }
    .nav-links a {
      text-decoration: none;
      color: #6b7280;
      font-size: 14px;
      font-weight: 500;
    }
    .nav-links a.active { color: #4f46e5; }
    .nav-links a:hover { color: #374151; }
  `]
})
export class AppComponent {
  constructor(public auth: AuthService) {}
}
