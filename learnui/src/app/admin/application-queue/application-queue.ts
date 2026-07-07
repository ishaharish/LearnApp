import { Component, OnInit, ChangeDetectorRef } from '@angular/core'; 
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ReactiveFormsModule, FormsModule, FormBuilder } from '@angular/forms';
import { AdminService } from '../../services/admin.service';

@Component({
  selector: 'app-application-queue',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, FormsModule],
  templateUrl: './application-queue.html',
  styleUrls: ['./application-queue.css']
})
export class ApplicationQueueComponent implements OnInit {
  // Collection matrix holding grouped placement partitions
  groupedInternships: any[] = [];
  loading = false;
  successMessage = '';
  errorMessage = '';

  showCertModal = false;
  certAppId: number | null = null;
  certUrl = '';
  issuingCert = false;

  constructor(
    private adminService: AdminService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadMasterQueue();
  }

  loadMasterQueue(): void {
    this.loading = true;
    this.clearMessages();

    this.adminService.getApplications().subscribe({
      next: (data: any[]) => {
        this.buildGroupedPipelines(data);
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err: any) => {
        console.error('Failed to load applications context streams:', err);
        this.errorMessage = 'Failed to sync applications pipeline matrices.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  buildGroupedPipelines(rawApps: any[]): void {
    const registryMap = new Map<number, any>();

    (rawApps || []).forEach(app => {
      // Pull and verify track target identifiers safely
      const trackId = app.internship?.internshipId || app.internshipId;
      if (!trackId) return;

      if (!registryMap.has(trackId)) {
        registryMap.set(trackId, {
          internshipId: trackId,
          title: app.internshipTitle || app.internship?.title || 'Open Position Track',
          domain: app.internship?.domain || 'General',
          minCgpaRequired: app.internship?.minCgpa || 5.5, // Reference criteria comparison threshold
          activeTab: 'Pending', // Default view pipeline focus
          records: []
        });
      }
      registryMap.get(trackId).records.push(app);
    });

    this.groupedInternships = Array.from(registryMap.values());
  }

  // Returns matching sub-arrays for the UI loops dynamically
  getPartitionedApps(trackGroup: any): any[] {
    return trackGroup.records.filter((a: any) => 
      a.status?.toLowerCase() === trackGroup.activeTab.toLowerCase()
    );
  }

  accept(id: number): void {
    this.clearMessages();
    this.adminService.acceptApplication(id).subscribe({
      next: () => {
        this.successMessage = 'Application status updated to Accepted. Student notified via email.';
        this.loadMasterQueue();
      },
      error: (err: any) => {
        console.error('Accept execution error:', err);
        this.errorMessage = 'Failed to accept student application.';
      }
    });
  }

  reject(id: number): void {
    if (!confirm('Are you sure you want to reject this student application request?')) return;
    this.clearMessages();
    this.adminService.rejectApplication(id).subscribe({
      next: () => {
        this.successMessage = 'Application status updated to Rejected. Student notified via email.';
        this.loadMasterQueue();
      },
      error: (err: any) => {
        console.error('Reject execution error:', err);
        this.errorMessage = 'Failed to reject student application.';
      }
    });
  }

  openCertModal(id: number): void {
    this.certAppId = id;
    this.certUrl = '';
    this.showCertModal = true;
    this.clearMessages();
  }

  closeCertModal(): void {
    this.showCertModal = false;
    this.certAppId = null;
    this.certUrl = '';
    this.issuingCert = false;
  }

  issueCert(): void {
    if (!this.certUrl.trim() || this.certAppId === null) return;

    this.issuingCert = true;
    this.adminService.issueCertificate(this.certAppId, { certificateUrl: this.certUrl }).subscribe({
      next: () => {
        this.successMessage = 'Verification completion certificate generated successfully.';
        this.closeCertModal();
        this.loadMasterQueue();
      },
      error: (err: any) => {
        console.error('Certificate issue submission failure:', err);
        this.errorMessage = 'Failed to issue graduation credential file mapping.';
        this.issuingCert = false;
      }
    });
  }

  clearMessages(): void {
    this.successMessage = '';
    this.errorMessage = '';
  }
}