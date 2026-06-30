import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { adminGuard } from './core/guards/admin.guard';
import { guestGuard } from './core/guards/guest.guard';
import { LayoutComponent } from './features/layout/layout.component';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./features/auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: '',
    component: LayoutComponent,
    children: [
    {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full',
      },
      {
        path: 'dashboard',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent)
      },
      {
        path: 'farms',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/farms/farms-list/farms-list.component').then(m => m.FarmsListComponent)
      },
      {
        path: 'crops',
        canActivate: [authGuard, adminGuard],
        loadComponent: () =>
          import('./features/crops/crops-list/crops-list.component').then(m => m.CropsListComponent)
      },
      {
        path: 'crops/:id/history',
        canActivate: [authGuard, adminGuard],
        loadComponent: () =>
          import('./features/crops/crop-history/crop-history.component').then(m => m.CropHistoryComponent)
      },
      {
        path: 'optimizations',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/optimizations/optimization-list/optimization-list.component')
            .then(m => m.OptimizationListComponent)
      },
      {
        path: 'optimizations/new',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/optimizations/optimization-wizard/optimization-wizard.component')
            .then(m => m.OptimizationWizardComponent)
      },
      {
        path: 'optimizations/:id/results',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/optimizations/optimization-results/optimization-results.component')
            .then(m => m.OptimizationResultsComponent)
      }
    ]
  }

];
