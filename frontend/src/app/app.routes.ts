import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./features/auth/pages/login-page/login-page.component').then(
        (m) => m.LoginPageComponent
      )
  },
  {
    path: 'debts',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/debts/pages/debt-search-page/debt-search-page.component').then(
        (m) => m.DebtSearchPageComponent
      )
  },
  { path: '**', redirectTo: 'login' }
];
