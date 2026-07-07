import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AdminService } from '../../services/admin.service';

@Component({
  selector: 'app-feedback-manager',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './feedback-manager.html',
  styleUrls: ['./feedback-manager.css']
})
export class FeedbackManagerComponent implements OnInit {
  internships: any[] = [];
  feedbacks: any[] = [];
  selectedId: number | null = null;
  loadingInternships = false;
  loadingFeedbacks = false;
  errorMessage = '';

  constructor(private adminService: AdminService) {}

  ngOnInit(): void {
    this.loadInternships();
  }

  loadInternships(): void {
    this.loadingInternships = true;
    this.errorMessage = '';
    this.adminService.getAllInternships().subscribe({
      next: (data: any[]) => {
        this.internships = data || [];
        this.loadingInternships = false;
      },
      error: (err: any) => {
        console.error('Failed to load internships', err);
        this.errorMessage = 'Failed to load internship programs.';
        this.loadingInternships = false;
      }
    });
  }

  onSelectInternship(id: number): void {
    if (this.selectedId === id) {
      this.selectedId = null;
      this.feedbacks = [];
      return;
    }
    this.selectedId = id;
    this.loadFeedbacks(id);
  }

  loadFeedbacks(id: number): void {
    this.loadingFeedbacks = true;
    this.feedbacks = [];
    this.adminService.getFeedback(id).subscribe({
      next: (data: any[]) => {
        this.feedbacks = data || [];
        this.loadingFeedbacks = false;
      },
      error: (err: any) => {
        console.error('Failed to load feedbacks', err);
        this.errorMessage = 'Failed to retrieve student responses.';
        this.loadingFeedbacks = false;
      }
    });
  }

  avgRating(feedbacks: any[]): number {
    if (!feedbacks || feedbacks.length === 0) return 0;
    const sum = feedbacks.reduce((acc: number, f: any) => acc + (f.rating || f.Rating || 0), 0);
    return Math.round((sum / feedbacks.length) * 10) / 10;
  }

  getStarArray(rating: number): boolean[] {
    return Array.from({ length: 5 }, (_, i) => i < Math.round(rating));
  }

  getInternshipById(id: number): any {
    return this.internships.find(i => (i.internshipId || i.InternshipId) === id);
  }
}