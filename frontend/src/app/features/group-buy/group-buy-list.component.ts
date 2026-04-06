import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { GroupBuyService } from '../../core/services/group-buy.service';
import { GroupBuy } from '../../shared/models/group-buy.model';
import { PagedResult } from '../../shared/models/api-response.model';

@Component({
  selector: 'app-group-buy-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  template: `
    <div>
      <div style="display: flex; align-items: center; justify-content: space-between; margin-bottom: 24px">
        <h1 style="font-size: 24px; font-weight: 700">團購列表</h1>
        <a routerLink="/group-buys/create" class="btn btn-primary">+ 發起團購</a>
      </div>

      <!-- Search & Filter -->
      <div class="card" style="margin-bottom: 20px; display: flex; gap: 12px; flex-wrap: wrap">
        <input type="text" [(ngModel)]="keyword" (keyup.enter)="search()"
               placeholder="搜尋商品名稱..." style="flex: 1; min-width: 200px">
        <select [(ngModel)]="statusFilter" (change)="search()" style="padding: 8px 12px; border: 1px solid #d1d5db; border-radius: 6px">
          <option value="">全部狀態</option>
          <option value="1">進行中</option>
          <option value="0">草稿</option>
          <option value="2">已截止</option>
          <option value="3">已完成</option>
        </select>
        <button class="btn btn-primary" (click)="search()">搜尋</button>
      </div>

      @if (loading) {
        <p style="color: #6b7280; text-align: center; padding: 40px">載入中...</p>
      } @else if (result && result.items.length > 0) {
        <div style="display: grid; grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); gap: 16px">
          @for (gb of result.items; track gb.id) {
            <a [routerLink]="['/group-buys', gb.id]" style="text-decoration: none; color: inherit">
              <div class="card" style="height: 100%; cursor: pointer; transition: transform 0.2s; display: flex; flex-direction: column">
                <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 8px">
                  <h3 style="font-size: 16px; font-weight: 600">{{ gb.title }}</h3>
                  <span class="badge" [class]="'badge-' + gb.status.toLowerCase()">{{ statusLabel(gb.status) }}</span>
                </div>
                <p style="color: #6b7280; font-size: 13px; margin-bottom: 8px">{{ gb.productName }}</p>
                @if (gb.description) {
                  <p style="font-size: 13px; color: #374151; margin-bottom: 12px; flex: 1">{{ gb.description | slice:0:80 }}...</p>
                }
                <div style="display: flex; justify-content: space-between; align-items: center; margin-top: auto">
                  <span style="font-size: 20px; font-weight: 700; color: #4f46e5">NT$ {{ gb.price | number }}</span>
                  <span style="font-size: 13px; color: #6b7280">{{ gb.currentQty }}/{{ gb.maxQty }} 份</span>
                </div>
                @if (gb.endAt) {
                  <p style="font-size: 12px; color: #9ca3af; margin-top: 8px">截止：{{ gb.endAt | date:'yyyy/MM/dd HH:mm' }}</p>
                }
              </div>
            </a>
          }
        </div>

        <!-- Pagination -->
        @if (result.totalPages > 1) {
          <div style="display: flex; justify-content: center; gap: 8px; margin-top: 32px">
            <button class="btn btn-secondary" [disabled]="page === 1" (click)="goPage(page - 1)">上一頁</button>
            <span style="align-self: center; font-size: 14px; color: #6b7280">{{ page }} / {{ result.totalPages }}</span>
            <button class="btn btn-secondary" [disabled]="page === result.totalPages" (click)="goPage(page + 1)">下一頁</button>
          </div>
        }
      } @else {
        <div style="text-align: center; padding: 60px; color: #6b7280">
          <p style="font-size: 18px">目前沒有團購</p>
        </div>
      }
    </div>
  `
})
export class GroupBuyListComponent implements OnInit {
  result: PagedResult<GroupBuy> | null = null;
  loading = true;
  page = 1;
  keyword = '';
  statusFilter = '';

  constructor(private groupBuyService: GroupBuyService) {}

  ngOnInit() { this.load(); }

  load() {
    this.loading = true;
    this.groupBuyService.getAll({
      page: this.page,
      pageSize: 12,
      keyword: this.keyword || undefined,
      status: this.statusFilter ? +this.statusFilter : undefined
    }).subscribe({
      next: res => { this.result = res.data ?? null; },
      complete: () => { this.loading = false; }
    });
  }

  search() { this.page = 1; this.load(); }
  goPage(p: number) { this.page = p; this.load(); }

  statusLabel(status: string): string {
    const map: Record<string, string> = {
      Draft: '草稿', Active: '進行中', Closed: '已截止',
      Completed: '已完成', Cancelled: '已取消'
    };
    return map[status] ?? status;
  }
}
