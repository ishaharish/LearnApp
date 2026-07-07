import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { StudentService } from '../services/student.service';
import { AuthService } from '../auth.service';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-student-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './student-dashboard.html',
  styleUrl: './student-dashboard.css'
})
export class StudentDashboard implements OnInit {
  userName = '';
  stats    = { total: 0, pending: 0, accepted: 0, rejected: 0 };
  recentApplications: any[] = [];
  eligibleInternships: any[] = [];
  isLoading = true;

  activeTab: 'active' | 'completed' = 'active';
  filteredApplications: any[] = [];
  opportunitySearch = '';
  filteredOpportunities: any[] = [];

  constructor(
    private studentService: StudentService,
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef 
  ) {}

  ngOnInit() {
    this.userName = this.authService.getUserName() || 'Student';
    this.activeTab = 'active';
    this.opportunitySearch = '';
    this.loadDashboard();
  }

  loadDashboard() {
    this.isLoading = true;
    this.cdr.detectChanges();

    this.studentService.getMyApplications().subscribe({
      next: (apps: any[]) => {
        const normalizedApps = Array.isArray(apps) ? apps : [];
        this.recentApplications = normalizedApps;
        this.stats.total    = normalizedApps.length;
        this.stats.pending  = normalizedApps.filter(a => (a.status || a.Status) === 'Pending').length;
        this.stats.accepted = normalizedApps.filter(a => (a.status || a.Status) === 'Accepted').length;
        this.stats.rejected = normalizedApps.filter(a => (a.status || a.Status) === 'Rejected').length;
        
        this.filterApplications();
        this.fetchOpportunities();
      },
      error: (err: any) => {
        console.error('Error fetching applications:', err);
        this.filterApplications();
        this.fetchOpportunities();
      }
    });
  }

  setTab(tab: 'active' | 'completed') {
    this.activeTab = tab;
    this.filterApplications();
  }

  filterApplications() {
    if (this.activeTab === 'active') {
      this.filteredApplications = this.recentApplications.filter(a => {
        const status = (a.status || a.Status);
        return status === 'Pending' || status === 'Accepted';
      });
    } else {
      this.filteredApplications = this.recentApplications.filter(a => {
        const status = (a.status || a.Status);
        return status === 'Completed' || status === 'Finished' || status === 'Rejected';
      });
    }
    this.cdr.detectChanges(); // ⚡ Forces instant single-click view update
  }

  private fetchOpportunities() {
    this.studentService.getEligibleInternships().subscribe({
      next: (list: any[]) => {
        const normalizedList = Array.isArray(list) ? list : [];
        this.eligibleInternships = normalizedList.map(item => {
          const max = item.MaxSlots || item.maxSlots || 0;
          const filled = item.FilledSlots || item.filledSlots || 0;
          const deadline = item.Deadline || item.deadline;
          return {
            internshipId: item.InternshipId || item.internshipId,
            title: item.Title || item.title,
            domain: item.Domain || item.domain,
            duration: item.Duration || item.duration,
            minCgpa: item.MinCgpa || item.minCgpa,
            maxBacklogs: item.MaxBacklogs !== undefined ? item.MaxBacklogs : item.maxBacklogs,
            maxSlots: max,
            slotsLeft: Math.max(0, max - filled),
            deadlineDays: deadline ? Math.max(0, Math.floor((new Date(deadline).getTime() - Date.now()) / 86400000)) : 0
          };
        });
        this.filterOpportunities();
        this.isLoading = false;
        this.cdr.detectChanges(); // ⚡ Flush arrays directly to the screen layout matrix
      },
      error: (err: any) => {
        console.error('Error fetching internships:', err);
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  filterOpportunities() {
    const q = (this.opportunitySearch || '').toLowerCase();
    this.filteredOpportunities = q
      ? this.eligibleInternships.filter(i =>
          (i.title || '').toLowerCase().includes(q) ||
          (i.domain || '').toLowerCase().includes(q))
      : [...this.eligibleInternships];
    this.cdr.detectChanges(); // ⚡ Ensure real-time search typing renders instantly
  }

  applyToPosition(internshipId: number) {
    this.router.navigate(['/student/internships'], { queryParams: { highlight: internshipId } });
  }

  getStatusColor(status: string): string {
    const s = status || 'Pending';
    return s === 'Accepted' ? 'text-success' : s === 'Rejected' ? 'text-danger' : 'text-warning';
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}