import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
    <div style="max-width: 400px; margin: 60px auto">
      <div class="card">
        <h2 style="margin-bottom: 24px; text-align: center">註冊</h2>
        <form [formGroup]="form" (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label>帳號 *</label>
            <input type="text" formControlName="account" placeholder="3-50 個字元">
          </div>
          <div class="form-group">
            <label>密碼 *</label>
            <input type="password" formControlName="password" placeholder="至少 6 個字元">
          </div>
          <div class="form-group">
            <label>姓名</label>
            <input type="text" formControlName="name" placeholder="選填">
          </div>
          <div class="form-group">
            <label>Email</label>
            <input type="email" formControlName="email" placeholder="選填">
          </div>
          @if (errorMsg) {
            <p class="error-msg" style="margin-bottom: 12px">{{ errorMsg }}</p>
          }
          @if (successMsg) {
            <p style="color: #059669; margin-bottom: 12px; font-size: 14px">{{ successMsg }}</p>
          }
          <button class="btn btn-primary" style="width: 100%" type="submit" [disabled]="loading">
            {{ loading ? '處理中...' : '註冊' }}
          </button>
        </form>
        <p style="text-align: center; margin-top: 16px; font-size: 14px; color: #6b7280">
          已有帳號？<a routerLink="/auth/login" style="color: #4f46e5">立即登入</a>
        </p>
      </div>
    </div>
  `
})
export class RegisterComponent {
  form: FormGroup;
  loading = false;
  errorMsg = '';
  successMsg = '';

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
    this.form = this.fb.group({
      account: ['', [Validators.required, Validators.minLength(3)]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      name: [''],
      email: ['', Validators.email]
    });
  }

  onSubmit() {
    if (this.form.invalid) return;
    this.loading = true;
    this.errorMsg = '';
    this.authService.register(this.form.value).subscribe({
      next: (res) => {
        if (res.success) {
          this.successMsg = '註冊成功！即將跳轉至登入頁...';
          setTimeout(() => this.router.navigate(['/auth/login']), 1500);
        } else {
          this.errorMsg = res.message ?? '註冊失敗';
        }
      },
      error: () => { this.errorMsg = '註冊失敗，請稍後再試'; },
      complete: () => { this.loading = false; }
    });
  }
}
