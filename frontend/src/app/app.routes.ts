import { Routes } from '@angular/router';
import { authGuard, adminGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes').then(m => m.authRoutes)
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'group-buys',
    children: [
      {
        path: '',
        loadComponent: () => import('./features/group-buy/group-buy-list.component').then(m => m.GroupBuyListComponent)
      },
      {
        path: 'create',
        canActivate: [authGuard],
        loadComponent: () => import('./features/group-buy/group-buy-form.component').then(m => m.GroupBuyFormComponent)
      },
      {
        path: ':id',
        loadComponent: () => import('./features/group-buy/group-buy-detail.component').then(m => m.GroupBuyDetailComponent)
      }
    ]
  },
  {
    path: 'my-orders',
    canActivate: [authGuard],
    loadComponent: () => import('./features/order/my-orders.component').then(m => m.MyOrdersComponent)
  },
  {
    path: 'admin',
    canActivate: [authGuard, adminGuard],
    loadChildren: () => import('./features/admin/admin.routes').then(m => m.adminRoutes)
  },
  { path: '**', redirectTo: '/dashboard' }
];
