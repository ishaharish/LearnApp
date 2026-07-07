import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-student-internships',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './internships.html',
  styleUrl: './internships.css'
})
export class InternshipsComponent implements OnInit {
  internships: any[] = [];
  filteredInternships: any[] = [];
  isLoading = true; // Handles only the initial page load fetch
  errorMsg = '';
  searchQuery = '';
  
  window = window; 
  selectedInternship: any = null;
  appliedIds: number[] = [];

  alertMsg = '';
  alertType: 'success' | 'danger' | '' = '';
  
  // 🎯 Track submitting state independently so the main layout doesn't vanish
  isSubmitting = false; 

  private apiUrl = 'http://localhost:5218/api/internship';

  constructor(
    private http: HttpClient,
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.loadInternships();
  }

  loadInternships() {
    this.isLoading = true;
    this.http.get<any[]>(this.apiUrl).subscribe({
      next: (data: any[]) => {
        this.internships = Array.isArray(data) ? data : [];
        this.filteredInternships = [...this.internships];

        this.appliedIds = this.internships
          .filter(i => i.isApplied || i.status === 'Pending' || i.Status === 'Pending' || i.status === 'Accepted' || i.Status === 'Accepted')
          .map(i => i.internshipId || i.InternshipId);

        this.route.queryParams.subscribe(params => {
          const highlightId = params['highlight'];
          if (highlightId) {
            const matched = this.internships.find(i => (i.internshipId || i.InternshipId) === +highlightId);
            if (matched) this.selectedInternship = matched;
          }
        });

        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Failed to load:', err);
        this.errorMsg = 'Failed to load available internships. Please check your network connection.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  filterSearch() {
    const q = this.searchQuery.toLowerCase().trim();
    this.filteredInternships = q 
      ? this.internships.filter(i => i.title?.toLowerCase().includes(q) || i.domain?.toLowerCase().includes(q))
      : [...this.internships];
    this.cdr.detectChanges();
  }

  selectRole(item: any) {
    this.selectedInternship = item;
    this.alertMsg = ''; 
    this.cdr.detectChanges();
  }

  applyToPosition(id: number) {
    // 🎯 Use isSubmitting instead of isLoading so the main page stays visible
    this.isSubmitting = true; 
    this.alertMsg = ''; 

    this.http.post(`http://localhost:5218/api/studentprofile/apply/${id}`, {}).subscribe({
      next: (res: any) => {
        this.appliedIds.push(id); 
        this.alertMsg = 'Application submitted successfully!';
        this.alertType = 'success';
        this.isSubmitting = false;
        this.cdr.detectChanges();
      },
      error: (err: any) => {
        this.isSubmitting = false;
        console.error('Submission failed:', err);
        
        this.alertMsg = err.error?.message || 'Eligibility verification check failed.';
        this.alertType = 'danger';
        this.cdr.detectChanges();
      }
    });
  }
}