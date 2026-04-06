import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse, PagedResult } from '../../shared/models/api-response.model';
import { User } from '../../shared/models/user.model';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [CommonModule],
  template: `
    <h1 style="font-size: 24px; font-weight: 700; margin-bottom: 24px">會員管理</h1>
    @if (loading) {
      <p style="color: #6b7280">載入中...</p>
    } @else if (result) {
      <div class="card" style="padding: 0; overflow: hidden">
        <table style="width: 100%; border-collapse: collapse">
          <thead>
            <tr style="background: #f9fafb">
              <th style="padding: 12px 16px; text-align: left">帳號</th>
              <th style="padding: 12px 16px; text-align: left">姓名</th>
              <th style="padding: 12px 16px; text-align: left">Email</th>
              <th style="padding: 12px 16px; text-align: center">角色</th>
              <th style="padding: 12px 16px; text-align: center">操作</th>
            </tr>
          </thead>
          <tbody>
            @for (user of result.items; track user.id) {
              <tr style="border-top: 1px solid #f3f4f6">
                <td style="padding: 12px 16px; font-weight: 500">{{ user.account }}</td>
                <td style="padding: 12px 16px">{{ user.name }}</td>
                <td style="padding: 12px 16px; color: #6b7280; font-size: 13px">{{ user.email }}</td>
                <td style="padding: 12px 16px; text-align: center">
                  <span class="badge" [class]="user.role === 'Admin' ? 'badge-active' : 'badge-draft'">
                    {{ user.role === 'Admin' ? '管理員' : '會員' }}
                  </span>
                </td>
                <td style="padding: 12px 16px; text-align: center">
                  <button class="btn btn-danger" style="font-size: 12px; padding: 4px 10px"
                          (click)="toggleStatus(user)">
                    停用
                  </button>
                </td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    }
  `
})
export class AdminUsersComponent implements OnInit {
  result: PagedResult<User> | null = null;
  loading = true;

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.http.get<ApiResponse<PagedResult<User>>>(`${environment.apiUrl}/admin/users`).subscribe({
      next: res => { this.result = res.data ?? null; },
      complete: () => { this.loading = false; }
    });
  }

  toggleStatus(user: User) {
    this.http.patch(`${environment.apiUrl}/admin/users/${user.id}/status`, { status: 1 }).subscribe();
  }
}
