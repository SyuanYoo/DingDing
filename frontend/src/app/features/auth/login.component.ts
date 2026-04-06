import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
    <div style="max-width: 400px; margin: 60px auto">
      <div class="card">
        <h2 style="margin-bottom: 24px; text-align: center">登入</h2>
        <form [formGroup]="form" (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label>帳號</label>
            <input type="text" formControlName="account" placeholder="請輸入帳號">
          </div>
          <div class="form-group">
            <label>密碼</label>
            <input type="password" formControlName="password" placeholder="請輸入密碼">
          </div>
          @if (errorMsg) {
            <p class="error-msg" style="margin-bottom: 12px">{{ errorMsg }}</p>
          }
          <button class="btn btn-primary" style="width: 100%" type="submit" [disabled]="loading">
            {{ loading ? '登入中...' : '登入' }}
          </button>
        </form>
        <p style="text-align: center; margin-top: 16px; font-size: 14px; color: #6b7280">
          還沒有帳號？<a routerLink="/auth/register" style="color: #4f46e5">立即註冊</a>
        </p>
      </div>
    </div>
  `
})
export class LoginComponent {
  form: FormGroup;
  loading = false;
  errorMsg = '';

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
    this.form = this.fb.group({
      account: ['', Validators.required],
      password: ['', Validators.required]
    });
  }

  onSubmit() {
    if (this.form.invalid) return;
    this.loading = true;
    this.errorMsg = '';
    this.authService.login(this.form.value).subscribe({
      next: (res) => {
        if (res.success) this.router.navigate(['/dashboard']);
        else this.errorMsg = res.message ?? '登入失敗';
      },
      error: () => { this.errorMsg = '登入失敗，請稍後再試'; },
      complete: () => { this.loading = false; }
    });
  }
}
