import { Routes } from '@angular/router';
import { OnboardingWizardComponent } from './features/onboarding/onboarding-wizard/onboarding-wizard.component';
import { MainLayoutComponent } from './layout/main-layout/main-layout.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { IdeaDetailComponent } from './features/ideas/idea-detail.component';
import { TrendsComponent } from './features/trends/trends.component';
import { RoadmapListComponent } from './features/roadmap/roadmap-list.component';
import { RoadmapDetailComponent } from './features/roadmap/roadmap-detail.component';
import { PricingComponent } from './features/pricing/pricing.component';
import { LandingComponent } from './features/public/landing/landing.component';

export const routes: Routes = [
  { path: '', loadComponent: () => import('./features/public/landing/landing.component').then(c => c.LandingComponent) },
  { path: 'blog', loadComponent: () => import('./features/public/blog-list/blog-list.component').then(c => c.BlogListComponent) },
  { path: 'blog/:slug', loadComponent: () => import('./features/public/blog-post/blog-post.component').then(c => c.BlogPostComponent) },
  { path: 'login', loadComponent: () => import('./features/auth/login.component').then(c => c.LoginComponent) },
  { path: 'register', loadComponent: () => import('./features/auth/register.component').then(c => c.RegisterComponent) },
  { path: 'onboarding', loadComponent: () => import('./features/onboarding/onboarding-wizard/onboarding-wizard.component').then(c => c.OnboardingWizardComponent) },
  { path: 'pricing', loadComponent: () => import('./features/pricing/pricing.component').then(c => c.PricingComponent) },
  {
    path: '',
    loadComponent: () => import('./layout/main-layout/main-layout.component').then(c => c.MainLayoutComponent),
    children: [
      { path: 'dashboard', loadComponent: () => import('./features/dashboard/dashboard.component').then(c => c.DashboardComponent) },
      { path: 'ideas/:id', loadComponent: () => import('./features/ideas/idea-detail.component').then(c => c.IdeaDetailComponent) },
      { path: 'trends', loadComponent: () => import('./features/trends/trends.component').then(c => c.TrendsComponent) },
      { path: 'roadmap', loadComponent: () => import('./features/roadmap/roadmap-list.component').then(c => c.RoadmapListComponent) },
      { path: 'roadmap/:id', loadComponent: () => import('./features/roadmap/roadmap-detail.component').then(c => c.RoadmapDetailComponent) }
    ]
  },
  { path: '**', redirectTo: '' }
];
