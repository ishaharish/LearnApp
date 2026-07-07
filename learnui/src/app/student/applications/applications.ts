import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';
import { StudentService } from '../../services/student.service';
import { AuthService } from '../../auth.service';

@Component({
  selector: 'app-applications',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './applications.html',
  styleUrl: './applications.css'
})
export class ApplicationsComponent implements OnInit {
  userName = '';
  applications: any[] = [];
  isLoading = true;

  selectedCert: any = null;
  verificationUrl = '';
  qrCodeUrl: SafeUrl | string = '';

  constructor(
    private studentService: StudentService,
    private authService: AuthService,
    private router: Router,
    private sanitizer: DomSanitizer
  ) {}

  ngOnInit() {
    this.userName = this.authService.getUserName() || 'Student';
    this.studentService.getMyApplications().subscribe({
      next: (data: any[]) => { 
        this.applications = data; 
        this.isLoading = false; 
      },
      error: () => { 
        this.isLoading = false; 
      }
    });
  }

  viewCertificate(app: any) {
    this.selectedCert = app;
    this.verificationUrl = `http://localhost:5218/verify-certificate/${app.applicationId}`;
    const rawQrUrl = `https://api.qrserver.com/v1/create-qr-code/?size=150x150&data=${encodeURIComponent(this.verificationUrl)}`;
    this.qrCodeUrl = this.sanitizer.bypassSecurityTrustResourceUrl(rawQrUrl);
  }

  closeCertificate() {
    this.selectedCert = null;
  }

  shareToLinkedIn() {
    if (!this.selectedCert) return;
    const titleStr = this.selectedCert.internship?.title || this.selectedCert.title || 'Internship Track';
    const domainStr = this.selectedCert.internship?.domain || this.selectedCert.domain || 'Technology';

    const title = encodeURIComponent(`I have successfully completed my ${titleStr}!`);
    const summary = encodeURIComponent(`Thrilled to share that I have wrapped up my placement track in ${domainStr}! Checked out verified credentials via InternConnect.`);
    const linkedinShareUrl = `https://www.linkedin.com/shareArticle?mini=true&url=${encodeURIComponent(this.verificationUrl)}&title=${title}&summary=${summary}`;
    
    window.open(linkedinShareUrl, '_blank', 'width=600,height=400,resizable=yes,scrollbars=yes');
  }

  statusClass(s: string): string {
    const status = s?.toLowerCase();
    if (status === 'accepted') return 'bg-success';
    if (status === 'rejected') return 'bg-danger';
    if (status === 'completed') return 'bg-info text-dark';
    return 'bg-warning text-dark';
  }

  statusIcon(s: string): string {
    const status = s?.toLowerCase();
    if (status === 'accepted') return 'bi-check-circle-fill';
    if (status === 'rejected') return 'bi-x-circle-fill';
    if (status === 'completed') return 'bi-award-fill';
    return 'bi-clock-fill';
  }

  logout() { 
    this.authService.logout(); 
    this.router.navigate(['/login']); 
  }
}