import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { OrderService } from '../../core/services/order.service';
import { Order } from '../../shared/models/order.model';

@Component({
  selector: 'app-my-orders',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <h1 style="font-size: 24px; font-weight: 700; margin-bottom: 24px">我的訂單</h1>

    @if (loading) {
      <p style="color: #6b7280">載入中...</p>
    } @else if (orders.length === 0) {
      <div class="card" style="text-align: center; padding: 60px">
        <p style="color: #6b7280; margin-bottom: 16px">您還沒有訂單</p>
        <a routerLink="/group-buys" class="btn btn-primary">去找團購</a>
      </div>
    } @else {
      <div class="card" style="padding: 0; overflow: hidden">
        <table style="width: 100%; border-collapse: collapse">
          <thead>
            <tr style="background: #f9fafb">
              <th style="padding: 14px 16px; text-align: left">商品</th>
              <th style="padding: 14px 16px; text-align: left">團購</th>
              <th style="padding: 14px 16px; text-align: right">數量</th>
              <th style="padding: 14px 16px; text-align: right">金額</th>
              <th style="padding: 14px 16px; text-align: center">狀態</th>
              <th style="padding: 14px 16px; text-align: center">操作</th>
            </tr>
          </thead>
          <tbody>
            @for (order of orders; track order.id) {
              <tr style="border-top: 1px solid #f3f4f6">
                <td style="padding: 14px 16px; font-weight: 500">{{ order.productSnapshot }}</td>
                <td style="padding: 14px 16px; color: #6b7280; font-size: 13px">{{ order.groupBuyTitle }}</td>
                <td style="padding: 14px 16px; text-align: right">{{ order.qty }}</td>
                <td style="padding: 14px 16px; text-align: right; font-weight: 600">
                  NT$ {{ (order.priceSnapshot * order.qty) | number }}
                </td>
                <td style="padding: 14px 16px; text-align: center">
                  <span class="badge" [class]="order.status === 'Active' ? 'badge-active' : 'badge-cancelled'">
                    {{ order.status === 'Active' ? '進行中' : '已取消' }}
                  </span>
                </td>
                <td style="padding: 14px 16px; text-align: center">
                  @if (order.status === 'Active') {
                    <button class="btn btn-danger" style="font-size: 12px; padding: 4px 10px"
                            (click)="cancel(order)">取消</button>
                  }
                </td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    }
  `
})
export class MyOrdersComponent implements OnInit {
  orders: Order[] = [];
  loading = true;

  constructor(private orderService: OrderService) {}

  ngOnInit() {
    this.orderService.getMyOrders().subscribe({
      next: res => { this.orders = res.data ?? []; },
      complete: () => { this.loading = false; }
    });
  }

  cancel(order: Order) {
    if (!confirm('確定要取消這筆訂單？')) return;
    this.orderService.cancelOrder(order.id).subscribe({
      next: res => {
        if (res.success) order.status = 'Cancelled';
      }
    });
  }
}
