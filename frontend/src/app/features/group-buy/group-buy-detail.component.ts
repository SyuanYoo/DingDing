import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { GroupBuyService } from '../../core/services/group-buy.service';
import { OrderService } from '../../core/services/order.service';
import { AuthService } from '../../core/services/auth.service';
import { GroupBuy } from '../../shared/models/group-buy.model';
import { Order } from '../../shared/models/order.model';

@Component({
  selector: 'app-group-buy-detail',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div style="max-width: 760px; margin: 0 auto">
      @if (loading) {
        <p style="color: #6b7280">載入中...</p>
      } @else if (gb) {
        <div class="card" style="margin-bottom: 24px">
          <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 16px">
            <h1 style="font-size: 24px; font-weight: 700">{{ gb.title }}</h1>
            <span class="badge" [class]="'badge-' + gb.status.toLowerCase()">{{ statusLabel(gb.status) }}</span>
          </div>
          <p style="color: #6b7280; margin-bottom: 4px">商品：{{ gb.productName }}</p>
          @if (gb.creatorName) {
            <p style="color: #6b7280; font-size: 13px; margin-bottom: 12px">發起人：{{ gb.creatorName }}</p>
          }
          @if (gb.description) {
            <p style="margin-bottom: 16px; line-height: 1.6">{{ gb.description }}</p>
          }
          <div style="display: flex; gap: 32px; flex-wrap: wrap">
            <div>
              <p style="font-size: 13px; color: #6b7280">單價</p>
              <p style="font-size: 24px; font-weight: 700; color: #4f46e5">NT$ {{ gb.price | number }}</p>
            </div>
            <div>
              <p style="font-size: 13px; color: #6b7280">跟團人數</p>
              <p style="font-size: 20px; font-weight: 600">{{ gb.currentQty }} / {{ gb.maxQty }}</p>
            </div>
            @if (gb.endAt) {
              <div>
                <p style="font-size: 13px; color: #6b7280">截止時間</p>
                <p style="font-size: 15px; font-weight: 500">{{ gb.endAt | date:'yyyy/MM/dd HH:mm' }}</p>
              </div>
            }
          </div>

          <!-- Progress bar -->
          <div style="margin-top: 16px; background: #e5e7eb; border-radius: 4px; height: 8px">
            <div style="background: #4f46e5; border-radius: 4px; height: 8px; transition: width 0.3s"
                 [style.width.%]="(gb.currentQty / gb.maxQty) * 100"></div>
          </div>
        </div>

        <!-- Join form -->
        @if (auth.isLoggedIn() && gb.status === 'Active') {
          <div class="card" style="margin-bottom: 24px">
            <h2 style="font-size: 18px; font-weight: 600; margin-bottom: 16px">立即跟團</h2>
            <form [formGroup]="orderForm" (ngSubmit)="joinGroupBuy()">
              <div style="display: flex; gap: 12px; align-items: flex-end">
                <div class="form-group" style="margin-bottom: 0; flex: 1">
                  <label>數量</label>
                  <input type="number" formControlName="qty" min="1" [max]="gb.maxQty - gb.currentQty">
                </div>
                <div class="form-group" style="margin-bottom: 0; flex: 2">
                  <label>備註</label>
                  <input type="text" formControlName="note" placeholder="選填">
                </div>
                <button type="submit" class="btn btn-primary" [disabled]="orderLoading" style="height: 38px">
                  {{ orderLoading ? '處理中...' : '跟團' }}
                </button>
              </div>
              @if (orderMsg) {
                <p [style.color]="orderSuccess ? '#059669' : '#ef4444'" style="margin-top: 8px; font-size: 14px">
                  {{ orderMsg }}
                </p>
              }
            </form>
          </div>
        }

        <!-- Orders list (for creator) -->
        @if (isCreator && orders.length > 0) {
          <div class="card">
            <h2 style="font-size: 18px; font-weight: 600; margin-bottom: 16px">跟團紀錄 ({{ orders.length }})</h2>
            <table style="width: 100%; border-collapse: collapse">
              <thead>
                <tr style="background: #f9fafb">
                  <th style="padding: 10px 12px; text-align: left; font-size: 13px">會員</th>
                  <th style="padding: 10px 12px; text-align: right; font-size: 13px">數量</th>
                  <th style="padding: 10px 12px; text-align: right; font-size: 13px">金額</th>
                  <th style="padding: 10px 12px; text-align: left; font-size: 13px">備註</th>
                </tr>
              </thead>
              <tbody>
                @for (o of orders; track o.id) {
                  <tr style="border-top: 1px solid #f3f4f6">
                    <td style="padding: 10px 12px">{{ o.userName }}</td>
                    <td style="padding: 10px 12px; text-align: right">{{ o.qty }}</td>
                    <td style="padding: 10px 12px; text-align: right">NT$ {{ (o.priceSnapshot * o.qty) | number }}</td>
                    <td style="padding: 10px 12px; font-size: 13px; color: #6b7280">{{ o.note }}</td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        }
      }
    </div>
  `
})
export class GroupBuyDetailComponent implements OnInit {
  gb: GroupBuy | null = null;
  orders: Order[] = [];
  loading = true;
  orderForm: FormGroup;
  orderLoading = false;
  orderMsg = '';
  orderSuccess = false;
  isCreator = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private fb: FormBuilder,
    private groupBuyService: GroupBuyService,
    private orderService: OrderService,
    public auth: AuthService
  ) {
    this.orderForm = this.fb.group({
      qty: [1, [Validators.required, Validators.min(1)]],
      note: ['']
    });
  }

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.groupBuyService.getById(id).subscribe({
      next: res => {
        this.gb = res.data ?? null;
        const userId = this.auth.currentUser()?.account;
        if (this.gb && this.auth.isLoggedIn()) {
          this.isCreator = this.gb.creatorId === this.auth.currentUser()?.account;
          this.orderService.getOrdersByGroupBuy(id).subscribe(r => {
            this.orders = r.data ?? [];
          });
        }
      },
      complete: () => { this.loading = false; }
    });
  }

  joinGroupBuy() {
    if (this.orderForm.invalid || !this.gb) return;
    this.orderLoading = true;
    this.orderMsg = '';
    this.orderService.createOrder(this.gb.id, this.orderForm.value).subscribe({
      next: res => {
        this.orderSuccess = res.success;
        this.orderMsg = res.message ?? (res.success ? '跟團成功！' : '跟團失敗');
        if (res.success) this.gb!.currentQty += this.orderForm.value.qty;
      },
      error: () => { this.orderMsg = '操作失敗'; this.orderSuccess = false; },
      complete: () => { this.orderLoading = false; }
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
