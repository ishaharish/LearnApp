import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { StudentService } from '../../services/student.service';
import { AuthService } from '../../auth.service';

@Component({
  selector: 'app-feedback',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './feedback.html'
})
export class FeedbackComponent implements OnInit {
  userName = '';
  applications: any[] = [];
  selectedApp: any = null;
  feedbackForm: FormGroup;
  isLoading = true;
  isSaving = false;
  successMsg = '';
  errorMsg = '';

  constructor(
    private studentService: StudentService,
    private authService: AuthService,
    private router: Router,
    private fb: FormBuilder
  ) {
    this.feedbackForm = this.fb.group({
      rating: [5, [Validators.required, Validators.min(1), Validators.max(5)]],
      comment: ['', [Validators.required, Validators.minLength(10)]]
    });
  }

  ngOnInit() {
    this.userName = this.authService.getUserName() || 'Student';
    this.loadEnrolledInternships();
  }

  loadEnrolledInternships() {
    this.isLoading = true;
    this.errorMsg = '';
    
    this.studentService.getMyApplications().subscribe({
      next: (apps: any[]) => {
        // 🟢 SIMPLIFIED: Instantly lists any internship where student has an approved path!
        this.applications = (apps || []).filter(a => {
          const statusLower = a.status?.toLowerCase();
          return (statusLower === 'accepted' || statusLower === 'completed') && a.internship;
        });
        this.isLoading = false;
      },
      error: () => {
        this.errorMsg = 'Failed to load your internship profile allocations.';
        this.isLoading = false;
      }
    });
  }

  selectApp(app: any) {
    this.selectedApp = app;
    this.feedbackForm.reset({ rating: 5, comment: '' });
    this.successMsg = '';
    this.errorMsg = '';
  }

  submitFeedback() {
    if (this.feedbackForm.invalid) { 
      this.feedbackForm.markAllAsTouched(); 
      return; 
    }
    
    this.isSaving = true;
    this.errorMsg = '';
    this.successMsg = '';

    const payload = {
      internshipId: this.selectedApp.internship.internshipId,
      ...this.feedbackForm.value
    };

    this.studentService.submitFeedback(payload).subscribe({
      next: () => {
        this.isSaving = false;
        this.successMsg = 'Feedback submitted successfully!';
        this.selectedApp = null;
        this.loadEnrolledInternships(); // Refresh list layout view instantly
      },
      error: (err: any) => {
        this.isSaving = false;
        this.errorMsg = err.error?.message || 'Failed to submit feedback response rules.';
      }
    });
  }

  stars(n: number): number[] { 
    return Array(n).fill(0); 
  }
  
  logout() { 
    this.authService.logout(); 
    this.router.navigate(['/login']); 
  }
}