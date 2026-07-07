import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-manage-internships',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './manage-internships.html',
  styleUrl: './manage-internships.css'
})
export class ManageInternshipsComponent implements OnInit {
  internships: any[] = [];
  isLoading = true;
  errorMsg = '';
  
  private apiUrl = 'http://localhost:5218/api/internship';
  private adminApiUrl = 'http://localhost:5218/api/admin'; // 👈 Centralized base admin router path

  selectedInternship: any = null;
  appliedIds: number[] = [];
  selectedApplicants: any[] = [];
  isApplicantsLoading = false;

  newInternship = {
    title: '',
    domain: 'UI / UX Design',
    description: '',
    minCgpa: 5.5,
    maxBacklogs: 0,
    duration: '6 Weeks'
  };

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.loadInternships();
  }

  loadInternships() {
    this.isLoading = true;
    this.errorMsg = '';

    this.http.get<any>(this.apiUrl).subscribe({
      next: (data: any) => {
        if (Array.isArray(data)) {
          this.internships = data;
        } else if (data && data.data && Array.isArray(data.data)) {
          this.internships = data.data;
        } else {
          this.internships = [];
        }

        // Attach candidate count track presentation indicators dynamically
        this.internships = this.internships.map((item, idx) => ({
          ...item,
          candidateCount: idx * 2 + 3
        }));

        this.appliedIds = this.internships
          .filter(i => i.status === 'Accepted' || i.Status === 'Accepted' || i.status === 'Pending' || i.Status === 'Pending')
          .map(i => i.internshipId || i.InternshipId);

        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMsg = 'Failed to load internships catalog.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  createInternshipPost() {
    if (!this.newInternship.title || !this.newInternship.description) return;

    this.http.post(`${this.adminApiUrl}/internship`, this.newInternship).subscribe({
      next: () => {
        this.clearFormInputs();
        this.loadInternships();
      },
      error: (err) => console.error('Creation endpoint processing failed:', err)
    });
  }

  selectRole(item: any) {
    this.selectedInternship = item;
    const targetId = item.internshipId || item.InternshipId;
    
    if (targetId) {
      this.isApplicantsLoading = true;
      this.selectedApplicants = [];
      this.cdr.detectChanges();

      this.http.get<any[]>(`${this.adminApiUrl}/internship-applicants/${targetId}`).subscribe({
        next: (res) => {
          this.selectedApplicants = res || [];
          this.isApplicantsLoading = false;
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Roster data load exception:', err);
          this.isApplicantsLoading = false;
          this.cdr.detectChanges();
        }
      });
    }
  }

  updateApplicationState(appId: number, targetStatus: string) {
    const action = targetStatus.toLowerCase() === 'accepted' ? 'accept' : 'reject';

    this.http.put(`${this.adminApiUrl}/applications/${appId}/${action}`, {}).subscribe({
      next: () => {
        if (this.selectedInternship) this.selectRole(this.selectedInternship);
      },
      error: (err) => console.error('Status modification update failure:', err)
    });
  }

  // 🎯 ROUTING FIX: Now correctly points to the admin controller delete signature address
  deleteInternship(id: number) {
    if (confirm('Are you sure you want to permanently delete this internship track?')) {
      this.http.delete(`${this.adminApiUrl}/internship/${id}`).subscribe({
        next: () => {
          // Immediately drop matching entry trace from display grid layout list arrays context
          this.internships = this.internships.filter(i => (i.internshipId || i.InternshipId) !== id);
          
          if (this.selectedInternship && (this.selectedInternship.internshipId === id || this.selectedInternship.InternshipId === id)) {
            this.selectedInternship = null;
          }
          this.cdr.detectChanges();
        },
        error: (err: any) => {
          console.error('Server side delete transaction rejected:', err);
          alert('Delete command failed. Please check backend connection profiles mapping configurations.');
        }
      });
    }
  }

  clearFormInputs() {
    this.newInternship = {
      title: '',
      domain: 'UI / UX Design',
      description: '',
      minCgpa: 5.5,
      maxBacklogs: 0,
      duration: '6 Weeks'
    };
    this.cdr.detectChanges();
  }
}