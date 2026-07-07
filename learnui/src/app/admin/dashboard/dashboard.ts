import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { AdminService } from '../../services/admin.service';
import { AuthService } from '../../auth.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.css']
})
export class AdminDashboardComponent implements OnInit {
  stats: {
    total: number;
    pending: number;
    accepted: number;
    rejected: number;
    completed: number;
    internships: number;
    students: number;
  } = {
    total: 0,
    pending: 0,
    accepted: 0,
    rejected: 0,
    completed: 0,
    internships: 0,
    students: 0
  };

  loading = true;

  constructor(
    private adminService: AdminService,
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.adminService.getStats().subscribe({
      next: (data: any) => {
        console.log('Dashboard stats received:', data);
        this.stats = {
          total: data.totalApplications || data.total || 0,
          pending: data.pendingApplications || data.pending || 0,
          accepted: data.acceptedApplications || data.accepted || 0,
          rejected: data.rejectedApplications || data.rejected || 0,
          completed: data.completedApplications || data.completed || 0,
          internships: data.activeInternships || data.internships || 0,
          students: data.totalStudents || data.students || 0
        };
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err: any) => {
        console.error('Failed to load stats', err);
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
