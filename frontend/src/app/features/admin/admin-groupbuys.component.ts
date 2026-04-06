import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse, PagedResult } from '../../shared/models/api-response.model';
import { GroupBuy } from '../../shared/models/group-buy.model';

@Component({
  selector: 'app-admin-groupbuys',
  standalone: true,
  imports: [CommonModule],
  template: `
    <h1 style="font-size: 24px; font-weight: 700; margin-bottom: 24px">團購管理</h1>
    @if (loading) {
      <p style="color: #6b7280">載入中...</p>
    } @else if (result) {
      <div class="card" style="padding: 0; overflow: hidden">
        <table style="width: 100%; border-collapse: collapse">
          <thead>
            <tr style="background: #f9fafb">
              <th style="padding: 12px 16px; text-align: left">標題</th>
              <th style="padding: 12px 16px; text-align: left">發起人</th>
              <th style="padding: 12px 16px; text-align: right">單價</th>
              <th style="padding: 12px 16px; text-align: center">進度</th>
              <th style="padding: 12px 16px; text-align: center">狀態</th>
              <th style="padding: 12px 16px; text-align: center">操作</th>
            </tr>
          </thead>
          <tbody>
            @for (gb of result.items; track gb.id) {
              <tr style="border-top: 1px solid #f3f4f6">
                <td style="padding: 12px 16px; font-weight: 500">{{ gb.title }}</td>
                <td style="padding: 12px 16px; color: #6b7280">{{ gb.creatorName }}</td>
                <td style="padding: 12px 16px; text-align: right">NT$ {{ gb.price | number }}</td>
                <td style="padding: 12px 16px; text-align: center; font-size: 13px">
                  {{ gb.currentQty }} / {{ gb.maxQty }}
                </td>
                <td style="padding: 12px 16px; text-align: center">
                  <span class="badge" [class]="'badge-' + gb.status.toLowerCase()">{{ statusLabel(gb.status) }}</span>
                </td>
                <td style="padding: 12px 16px; text-align: center">
                  <button class="btn btn-danger" style="font-size: 12px; padding: 4px 10px"
                          (click)="cancel(gb)">取消</button>
                </td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    }
  `
})
export class AdminGroupBuysComponent implements OnInit {
  result: PagedResult<GroupBuy> | null = null;
  loading = true;

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.http.get<ApiResponse<PagedResult<GroupBuy>>>(`${environment.apiUrl}/admin/groupbuys`).subscribe({
      next: res => { this.result = res.data ?? null; },
      complete: () => { this.loading = false; }
    });
  }

  cancel(gb: GroupBuy) {
    if (!confirm(`確定要取消「${gb.title}」？`)) return;
    this.http.patch(`${environment.apiUrl}/admin/groupbuys/${gb.id}/status`, { status: 4 }).subscribe({
      next: () => { gb.status = 'Cancelled'; }
    });
  }

  statusLabel(status: string): string {
    const map: Record<string, string> = {
      Draft: '草稿', Active: '進行中', Closed: '已截止',
      Completed: '已完成', Cancelled: '已取消'
    };
    return map[status] ?? status;
  }
}
