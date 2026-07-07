import { Routes } from '@angular/router';
import { studentGuard, adminGuard } from './guards/auth.guard';

// 💡 REMOVED static imports of LoginComponent and RegisterComponent to fully unlock lazy loading!

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  
  // ⚡ Lazy loaded Login & Register so the app boots up instantly
  { 
    path: 'login',     
    loadComponent: () => import('./login/login').then(m => m.LoginComponent) 
  },
  { 
    path: 'register',  
    loadComponent: () => import('./register/register').then(m => m.RegisterComponent) 
  },
  {
    path: 'verify-otp',
    loadComponent: () => import('./otp-verification/otp-verification').then(m => m.OtpVerificationComponent)
  },

  // ── Student Routes ──────────────────────────────────────────────
  {
    path: 'student-dashboard',
    loadComponent: () => import('./student-dashboard/student-dashboard').then(m => m.StudentDashboard),
    canActivate: [studentGuard]
  },
  // ── Student Routes ──────────────────────────────────────────────
  {
    path: 'student/internships',
    // 🎯 Point to internships.ts and use InternshipsComponent
    loadComponent: () => import('./student/internships/internships').then(m => m.InternshipsComponent),
    canActivate: [studentGuard]
  },
  {
    path: 'student/applications',
    loadComponent: () => import('./student/applications/applications').then(m => m.ApplicationsComponent),
    canActivate: [studentGuard]
  },
  {
    path: 'student/profile',
    loadComponent: () => import('./student/profile/profile').then(m => m.ProfileComponent),
    canActivate: [studentGuard]
  },
  {
    path: 'student/materials',
    loadComponent: () => import('./student/materials/materials').then(m => m.MaterialsComponent),
    canActivate: [studentGuard]
  },
  {
    path: 'student/feedback',
    loadComponent: () => import('./student/feedback/feedback').then(m => m.FeedbackComponent),
    canActivate: [studentGuard]
  },

  // ── Admin Routes ────────────────────────────────────────────────
  {
    path: 'admin',
    loadComponent: () => import('./admin/admin-layout/admin-layout').then(m => m.AdminLayoutComponent),
    canActivate: [adminGuard],
    children: [
      {
        path: 'dashboard',
        loadComponent: () => import('./admin/dashboard/dashboard').then(m => m.AdminDashboardComponent)
      },
      {
        path: 'internships',
        loadComponent: () => import('./admin/manage-internships/manage-internships').then(m => m.ManageInternshipsComponent)
      },
      {
        path: 'applications',
        loadComponent: () => import('./admin/application-queue/application-queue').then(m => m.ApplicationQueueComponent)
      },
      {
        path: 'materials',
        loadComponent: () => import('./admin/study-materials/study-materials').then(m => m.AdminMaterialsComponent)
      },
      {
        path: 'feedback',
        loadComponent: () => import('./admin/feedback-manager/feedback-manager').then(m => m.FeedbackManagerComponent)
      }
    ]
  },

  { path: '**', redirectTo: '/login' }
];