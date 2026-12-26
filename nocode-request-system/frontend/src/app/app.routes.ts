import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';


export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/login/login').then((m) => m.Login)
  },
  {
    path: 'requests',
    canActivate: [authGuard],
    loadComponent: () => import('./features/requests/requests-list').then((m) => m.RequestsList)
  },
  {
    path: 'admin/forms',
    canActivate: [authGuard, roleGuard(['Admin'])],
    loadComponent: () => import('./features/admin-forms/admin-forms-list').then((m) => m.AdminFormsList)
  },
  {
    path: 'admin/forms/new',
    canActivate: [authGuard, roleGuard(['Admin'])],
    loadComponent: () => import('./features/admin-forms/admin-form-editor').then((m) => m.AdminFormEditor)
  },
  {
    path: 'admin/forms/:id/edit',
    canActivate: [authGuard, roleGuard(['Admin'])],
    loadComponent: () => import('./features/admin-forms/admin-form-editor').then((m) => m.AdminFormEditor)
  },
  {
    path: 'requests/new',
    canActivate: [authGuard],
    loadComponent: () => import('./features/requests/request-editor').then((m) => m.RequestEditor)
  },
  {
    path: 'requests/:id/edit',
    canActivate: [authGuard],
    loadComponent: () => import('./features/requests/request-editor').then((m) => m.RequestEditor)
  },
    {
    path: 'requests',
    canActivate: [authGuard],
    loadComponent: () => import('./features/requests/requests-list').then((m) => m.RequestsList)
  },
  {
    path: 'requests/new',
    canActivate: [authGuard],
    loadComponent: () => import('./features/requests/request-editor').then((m) => m.RequestEditor)
  },
  {
    path: 'requests/:id/edit',
    canActivate: [authGuard],
    loadComponent: () => import('./features/requests/request-editor').then((m) => m.RequestEditor)
  },
  {
    path: 'requests/:id',
    canActivate: [authGuard],
    loadComponent: () => import('./features/requests/request-detail').then((m) => m.RequestDetail)
  },
  { path: '', redirectTo: 'requests', pathMatch: 'full' },
  { path: '**', redirectTo: 'requests' }
];