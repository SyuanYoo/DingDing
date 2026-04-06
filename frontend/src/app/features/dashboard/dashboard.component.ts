import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../shared/models/api-response.model';
import { GroupBuy } from '../../shared/models/group-buy.model';
import { Order } from '../../shared/models/order.model';
import { AuthService } from '../../core/services/auth.service';

interface DashboardData {
  availableToday: GroupBuy[];
  closingSoon: GroupBuy[];
  myGroupBuys: GroupBuy[];
  myOrders: Order[];
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div>
      <h1 style="font-size: 24px; font-weight: 700; margin-bottom: 24px">
        歡迎回來，{{ auth.currentUser()?.name ?? auth.currentUser()?.account }} 👋
      </h1>

      @if (loading) {
        <p style="color: #6b7280">載入中...</p>
      } @else if (data) {
        <!-- 即將截止 -->
        @if (data.closingSoon.length > 0) {
          <div style="margin-bottom: 32px">
            <h2 style="font-size: 18px; font-weight: 600; margin-bottom: 12px">⏰ 即將截止</h2>
            <div class="grid">
              @for (gb of data.closingSoon; track gb.id) {
                <a [routerLink]="['/group-buys', gb.id]" class="card group-buy-card">
                  <h3>{{ gb.title }}</h3>
                  <p class="product">{{ gb.productName }}</p>
                  <p class="price">NT$ {{ gb.price | number }}</p>
                  <p class="qty">{{ gb.currentQty }} / {{ gb.maxQty }} 份</p>
                  <p class="end-at" style="color: #ef4444">截止：{{ gb.endAt | date:'MM/dd HH:mm' }}</p>
                </a>
              }
            </div>
          </div>
        }

        <!-- 今日開放 -->
        <div style="margin-bottom: 32px">
          <h2 style="font-size: 18px; font-weight: 600; margin-bottom: 12px">🛒 今日可跟團</h2>
          @if (data.availableToday.length === 0) {
            <p style="color: #6b7280">目前沒有開放中的團購</p>
          } @else {
            <div class="grid">
              @for (gb of data.availableToday; track gb.id) {
                <a [routerLink]="['/group-buys', gb.id]" class="card group-buy-card">
                  <h3>{{ gb.title }}</h3>
                  <p class="product">{{ gb.productName }}</p>
                  <p class="price">NT$ {{ gb.price | number }}</p>
                  <p class="qty">{{ gb.currentQty }} / {{ gb.maxQty }} 份</p>
                </a>
              }
            </div>
          }
        </div>

        <!-- 我的團購 -->
        <div style="margin-bottom: 32px">
          <div style="display: flex; align-items: center; justify-content: space-between; margin-bottom: 12px">
            <h2 style="font-size: 18px; font-weight: 600">📦 我的團購</h2>
            <a routerLink="/group-buys/create" class="btn btn-primary" style="font-size: 13px; padding: 6px 12px">+ 發起團購</a>
          </div>
          @if (data.myGroupBuys.length === 0) {
            <p style="color: #6b7280">您還沒有發起任何團購</p>
          } @else {
            <div class="grid">
              @for (gb of data.myGroupBuys; track gb.id) {
                <a [routerLink]="['/group-buys', gb.id]" class="card group-buy-card">
                  <h3>{{ gb.title }}</h3>
                  <span class="badge" [class]="'badge-' + gb.status.toLowerCase()">{{ statusLabel(gb.status) }}</span>
                  <p class="qty" style="margin-top: 8px">{{ gb.currentQty }} / {{ gb.maxQty }} 份</p>
                </a>
              }
            </div>
          }
        </div>

        <!-- 我的訂單 -->
        <div>
          <h2 style="font-size: 18px; font-weight: 600; margin-bottom: 12px">🧾 我的訂單</h2>
          @if (data.myOrders.length === 0) {
            <p style="color: #6b7280">您還沒有跟團紀錄</p>
          } @else {
            <div class="card" style="padding: 0; overflow: hidden">
              <table style="width: 100%; border-collapse: collapse">
                <thead>
                  <tr style="background: #f9fafb">
                    <th style="padding: 12px 16px; text-align: left; font-size: 13px">商品</th>
                    <th style="padding: 12px 16px; text-align: right; font-size: 13px">數量</th>
                    <th style="padding: 12px 16px; text-align: right; font-size: 13px">金額</th>
                    <th style="padding: 12px 16px; text-align: center; font-size: 13px">狀態</th>
                  </tr>
                </thead>
                <tbody>
                  @for (order of data.myOrders; track order.id) {
                    <tr style="border-top: 1px solid #f3f4f6">
                      <td style="padding: 12px 16px">
                        <div style="font-weight: 500">{{ order.productSnapshot }}</div>
                        <div style="font-size: 12px; color: #6b7280">{{ order.groupBuyTitle }}</div>
                      </td>
                      <td style="padding: 12px 16px; text-align: right">{{ order.qty }}</td>
                      <td style="padding: 12px 16px; text-align: right">NT$ {{ (order.priceSnapshot * order.qty) | number }}</td>
                      <td style="padding: 12px 16px; text-align: center">
                        <span class="badge" [class]="order.status === 'Active' ? 'badge-active' : 'badge-cancelled'">
                          {{ order.status === 'Active' ? '進行中' : '已取消' }}
                        </span>
                      </td>
                    </tr>
                  }
                </tbody>
              </table>
            </div>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(240px, 1fr)); gap: 16px; }
    .group-buy-card { text-decoration: none; color: inherit; transition: transform 0.2s, box-shadow 0.2s; display: block; }
    .group-buy-card:hover { transform: translateY(-2px); box-shadow: 0 4px 12px rgba(0,0,0,0.1); }
    .group-buy-card h3 { font-size: 15px; font-weight: 600; margin-bottom: 6px; }
    .group-buy-card .product { font-size: 13px; color: #6b7280; margin-bottom: 8px; }
    .group-buy-card .price { font-size: 18px; font-weight: 700; color: #4f46e5; margin-bottom: 4px; }
    .group-buy-card .qty { font-size: 13px; color: #6b7280; }
  `]
})
export class DashboardComponent implements OnInit {
  data: DashboardData | null = null;
  loading = true;

  constructor(private http: HttpClient, public auth: AuthService) {}

  ngOnInit() {
    this.http.get<ApiResponse<DashboardData>>(`${environment.apiUrl}/dashboard`).subscribe({
      next: res => { this.data = res.data ?? null; },
      complete: () => { this.loading = false; }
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
