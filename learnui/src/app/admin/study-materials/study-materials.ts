import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpHeaders } from '@angular/common/http';

@Component({
  selector: 'app-admin-materials',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './study-materials.html',
  styleUrl: './study-materials.css'
})
export class AdminMaterialsComponent implements OnInit {
  internships: any[] = [];
  uploadedMaterials: any[] = [];
  
  isLoadingInternships = false;
  isLoadingMaterials = false;
  selectedInternshipId: number | null = null;
  selectedInternshipTitle = '';

  activeFormMode: 'Syllabus' | 'Assessment' = 'Syllabus';

  chapterModel = {
    internshipId: null as number | null,
    chapterNumber: 1,
    chapterName: '',
    description: '',
    readingLink: ''
  };

  questionModel = {
    internshipId: null as number | null,
    questionText: '',
    optionA: '',
    optionB: '',
    optionC: '',
    optionD: '',
    correctOption: 'A'
  };

  private baseUrl = 'http://localhost:5218/api';

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadActiveInternships();
  }

  // 🎯 Security Token Authorization Providers Header Factory
  private getAuthHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
  }

  // 🎯 Angular DOM Row Tracking Optimizing Blueprint
  trackMaterialById(index: number, item: any): number {
    return item.MaterialId || item.materialId || index;
  }

  loadActiveInternships(): void {
    this.isLoadingInternships = true;
    this.http.get<any[]>(`${this.baseUrl}/internship`).subscribe({
      next: (data) => {
        this.internships = data || [];
        this.isLoadingInternships = false;
        this.cdr.detectChanges();
      },
      error: () => this.isLoadingInternships = false
    });
  }

  selectInternshipTrack(id: number, title: string): void {
    this.selectedInternshipId = id;
    this.selectedInternshipTitle = title;
    this.chapterModel.internshipId = id;
    this.questionModel.internshipId = id;
    this.loadMaterialsForTrack(id);
  }

  loadMaterialsForTrack(internshipId: number): void {
    this.isLoadingMaterials = true;
    this.http.get<any[]>(`${this.baseUrl}/admin/materials/${internshipId}`, { headers: this.getAuthHeaders() }).subscribe({
      next: (res) => {
        this.uploadedMaterials = res || [];
        this.isLoadingMaterials = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Fetch exception handler catch:', err);
        this.isLoadingMaterials = false;
      }
    });
  }

  submitChapter(): void {
    if (!this.chapterModel.chapterName || !this.chapterModel.readingLink) return;

    this.http.post(`${this.baseUrl}/admin/materials`, this.chapterModel, { headers: this.getAuthHeaders() }).subscribe({
      next: () => {
        this.resetChapterForm();
        if (this.selectedInternshipId) this.loadMaterialsForTrack(this.selectedInternshipId);
      },
      error: (err) => console.error('Publish chapter transaction failure mapping:', err)
    });
  }

  submitQuestion(): void {
    if (!this.questionModel.questionText || !this.questionModel.optionA || !this.questionModel.optionB) return;

    this.http.post(`${this.baseUrl}/admin/assessments/add-question`, this.questionModel, { headers: this.getAuthHeaders() }).subscribe({
      next: () => {
        alert('Question added to quiz bank successfully.');
        this.resetQuestionForm();
      },
      error: (err) => console.error('MCQ matrix serialization commit execution error:', err)
    });
  }

  // 🎯 FIXED: Fully defensive validation check mapping with dual database entity casing filters
  deleteMaterialNode(id: number): void {
    if (!id) {
      console.error('[UNABLE TO DELETE]: Resolved id token evaluate as undefined.');
      return;
    }

    if (confirm('Are you sure you want to permanently delete this chapter node reference?')) {
      this.http.delete(`${this.baseUrl}/admin/materials/${id}`, { headers: this.getAuthHeaders() }).subscribe({
        next: () => {
          // Instantly scrubs matching indices arrays elements regardless of server side serialization casing configurations
          this.uploadedMaterials = this.uploadedMaterials.filter(
            m => m.materialId !== id && m.MaterialId !== id
          );
          this.cdr.detectChanges();
        },
        error: (err) => console.error('Node elimination request transmission failure:', err)
      });
    }
  }

  resetChapterForm(): void {
    this.chapterModel.chapterNumber = this.chapterModel.chapterNumber + 1;
    this.chapterModel.chapterName = '';
    this.chapterModel.description = '';
    this.chapterModel.readingLink = '';
  }

  resetQuestionForm(): void {
    this.questionModel.questionText = '';
    this.questionModel.optionA = '';
    this.questionModel.optionB = '';
    this.questionModel.optionC = '';
    this.questionModel.optionD = '';
    this.questionModel.correctOption = 'A';
  }
}