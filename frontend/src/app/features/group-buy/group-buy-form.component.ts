import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { GroupBuyService } from '../../core/services/group-buy.service';

@Component({
  selector: 'app-group-buy-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div style="max-width: 640px; margin: 0 auto">
      <h1 style="font-size: 24px; font-weight: 700; margin-bottom: 24px">發起團購</h1>
      <div class="card">
        <form [formGroup]="form" (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label>團購標題 *</label>
            <input type="text" formControlName="title" placeholder="例：北海道生乳起司蛋糕">
          </div>
          <div class="form-group">
            <label>商品名稱 *</label>
            <input type="text" formControlName="productName" placeholder="商品名稱">
          </div>
          <div class="form-group">
            <label>商品描述</label>
            <textarea formControlName="description" rows="4" placeholder="詳細說明商品內容、規格..."></textarea>
          </div>
          <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px">
            <div class="form-group">
              <label>單價 (NT$) *</label>
              <input type="number" formControlName="price" placeholder="0" min="1">
            </div>
            <div class="form-group">
              <label>最大數量 *</label>
              <input type="number" formControlName="maxQty" placeholder="0" min="1">
            </div>
          </div>
          <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px">
            <div class="form-group">
              <label>開始時間</label>
              <input type="datetime-local" formControlName="startAt">
            </div>
            <div class="form-group">
              <label>截止時間</label>
              <input type="datetime-local" formControlName="endAt">
            </div>
          </div>
          @if (errorMsg) {
            <p class="error-msg" style="margin-bottom: 12px">{{ errorMsg }}</p>
          }
          <div style="display: flex; gap: 12px; justify-content: flex-end">
            <button type="button" class="btn btn-secondary" (click)="cancel()">取消</button>
            <button type="submit" class="btn btn-primary" [disabled]="loading">
              {{ loading ? '建立中...' : '建立團購' }}
            </button>
          </div>
        </form>
      </div>
    </div>
  `
})
export class GroupBuyFormComponent {
  form: FormGroup;
  loading = false;
  errorMsg = '';

  constructor(private fb: FormBuilder, private groupBuyService: GroupBuyService, private router: Router) {
    this.form = this.fb.group({
      title: ['', Validators.required],
      productName: ['', Validators.required],
      description: [''],
      price: [null, [Validators.required, Validators.min(1)]],
      maxQty: [null, [Validators.required, Validators.min(1)]],
      startAt: [null],
      endAt: [null]
    });
  }

  onSubmit() {
    if (this.form.invalid) return;
    this.loading = true;
    this.errorMsg = '';
    this.groupBuyService.create(this.form.value).subscribe({
      next: res => {
        if (res.success) this.router.navigate(['/group-buys']);
        else this.errorMsg = res.message ?? '建立失敗';
      },
      error: () => { this.errorMsg = '建立失敗，請稍後再試'; },
      complete: () => { this.loading = false; }
    });
  }

  cancel() { this.router.navigate(['/group-buys']); }
}
