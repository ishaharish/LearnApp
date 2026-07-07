import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms'; 
import { StudentService } from '../../services/student.service';
import { AuthService } from '../../auth.service';
import { HttpClient, HttpHeaders } from '@angular/common/http';

@Component({
  selector: 'app-materials',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './materials.html',
  styleUrl: './materials.css'
})
export class MaterialsComponent implements OnInit {
  userName = '';
  isLoading = true;
  noAccess = false;
  
  internshipId: number | null = null;
  acceptedInternships: any[] = [];
  
  activeTab: 'materials' | 'assessment' = 'materials';
  
  trackChaptersMap: { [key: number]: any[] } = {};
  trackProgressMap: { [key: number]: number } = {};

  // ASSESSMENT VARIABLES
  quizProfile: any = null;
  quizQuestions: any[] = [];
  studentAnswers: { [questionId: number]: string } = {}; 
  quizScore: number | null = null;
  quizPassed: boolean | null = null;
  hasSubmittedQuiz = false;
  
  isSubmittingCompletion = false;
  completionSuccessMessage = '';

  private baseUrl = 'http://localhost:5218/api';

  constructor(
    private studentService: StudentService, 
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute,
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.userName = this.authService.getUserName() || 'Student';
    
    this.route.queryParams.subscribe(params => {
      const idParam = params['internshipId'];
      if (idParam) {
        this.internshipId = Number(idParam);
      }
    });

    this.studentService.getMyApplications().subscribe({
      next: (apps: any[]) => {
        this.acceptedInternships = (apps || []).filter(
          a => (a.status?.toLowerCase() === 'accepted' || a.status?.toLowerCase() === 'completed') && a.internship?.internshipId
        );

        if (this.acceptedInternships.length === 0) {
          this.isLoading = false;
          this.noAccess = true;
          return;
        }

        if (!this.internshipId && this.acceptedInternships.length > 0) {
          this.internshipId = this.acceptedInternships[0].internship.internshipId;
        }

        this.loadClassroomData();
      },
      error: () => { 
        this.isLoading = false; 
      }
    });
  }

  private getAuthHeaders(): HttpHeaders {
    return new HttpHeaders({
      'Authorization': `Bearer ${localStorage.getItem('token')}`
    });
  }

  loadClassroomData() {
    let loadedCount = 0;
    
    this.acceptedInternships.forEach(app => {
      const currentId = app.internship.internshipId;
      
      this.studentService.getMaterials(currentId).subscribe({
        next: (data: any[]) => {
          if (Array.isArray(data) && data.length > 0) {
            this.trackChaptersMap[currentId] = data.map((m) => ({
              id: m.materialId,
              title: m.title || 'Untitled Module Node',
              description: m.description || 'Access attached document criteria layers for execution guidelines.',
              fileUrl: m.link || m.fileUrl, 
              uploadedAt: m.uploadedAt,
              isCompleted: false
            }));
          } else {
            this.trackChaptersMap[currentId] = this.generateFallbackChapters();
          }

          // 🟢 RESTORE AND RETRIEVE SNAPSHOT STATES FROM LOCALSTORAGE AFTER REFRESH
          this.loadLocalSavedProgress(currentId);
          this.recalculatePercentageLocally(currentId);
          
          loadedCount++;
          if (loadedCount === this.acceptedInternships.length) {
            this.isLoading = false;
            if (this.internshipId) this.loadCourseAssessment(this.internshipId);
          }
        },
        error: () => {
          this.trackChaptersMap[currentId] = this.generateFallbackChapters();
          this.loadLocalSavedProgress(currentId);
          this.recalculatePercentageLocally(currentId);
          
          loadedCount++;
          if (loadedCount === this.acceptedInternships.length) {
            this.isLoading = false;
            if (this.internshipId) this.loadCourseAssessment(this.internshipId);
          }
        }
      });
    });
  }

  generateFallbackChapters() {
    return [
      { id: 101, title: 'Chapter 1: Environmental Architecture Configurations', description: 'Core scaffolding baseline parameters setup.', isCompleted: false },
      { id: 102, title: 'Chapter 2: Backend System Layer Data Flow Operations', description: 'Pipeline validation execution processes logic rules maps.', isCompleted: false },
      { id: 103, title: 'Chapter 3: Asynchronous API Interface Communications', description: 'Service handling and token tracking models integration.', isCompleted: false },
      { id: 104, title: 'Chapter 4: Comprehensive Surface Security Optimization', description: 'Performance and validation matrices optimization routines.', isCompleted: false },
      { id: 105, title: 'Chapter 5: Production Build Deployment Protocols', description: 'Packaging code releases and architectural documentation blueprints.', isCompleted: false }
    ];
  }

  selectActiveTrack(id: number) {
    this.internshipId = id;
    this.activeTab = 'materials';
    this.resetQuizState();
    this.loadCourseAssessment(id);
  }

  toggleModuleProgress(chapter: any) {
    // Toggles state safely instantly on-screen
    chapter.isCompleted = !chapter.isCompleted;
    if (this.internshipId) {
      this.recalculatePercentageLocally(this.internshipId);
    }
  }

  // 🟢 METHOD: BIND SAVED CHAPTER IDS FROM STORAGE INDICES COUPLING
  loadLocalSavedProgress(internshipId: number) {
    const savedString = localStorage.getItem(`track_${internshipId}_completed_nodes`);
    if (savedString && this.trackChaptersMap[internshipId]) {
      const completedIds: number[] = JSON.parse(savedString);
      this.trackChaptersMap[internshipId].forEach(ch => {
        if (completedIds.includes(ch.id)) {
          ch.isCompleted = true;
        }
      });
    }
  }

  // 🟢 ACTION TRIGGER METHOD: EXPLICIT 'SAVE PROGRESS' BUTTON ON INTERFACE
  saveCurrentProgressSnapshot() {
    if (!this.internshipId || !this.trackChaptersMap[this.internshipId]) return;

    const completedIds = this.trackChaptersMap[this.internshipId]
      .filter(ch => ch.isCompleted)
      .map(ch => ch.id);

    // Save state string to persist securely across browser reloads
    localStorage.setItem(`track_${this.internshipId}_completed_nodes`, JSON.stringify(completedIds));
    this.recalculatePercentageLocally(this.internshipId);
    
    alert('Syllabus timeline progress state snapshots logged successfully!');
  }

  recalculatePercentageLocally(internshipId: number) {
    const total = this.trackChaptersMap[internshipId]?.length || 0;
    if (total === 0) {
      this.trackProgressMap[internshipId] = 0;
      return;
    }
    const completedCount = this.trackChaptersMap[internshipId].filter(ch => ch.isCompleted).length;
    this.trackProgressMap[internshipId] = Math.round((completedCount / total) * 100);
  }

  loadCourseAssessment(internshipId: number): void {
    this.http.get<any>(`${this.baseUrl}/admin/assessments/take/${internshipId}`, { headers: this.getAuthHeaders() }).subscribe({
      next: (res) => {
        if (res) {
          this.quizProfile = res;
          this.quizQuestions = res.questions || [];
        }
        this.cdr.detectChanges();
      },
      error: () => console.warn('No quiz published matching this track context matrix yet.')
    });
  }

  selectOption(questionId: number, optionLetter: string): void {
    if (this.hasSubmittedQuiz) return;
    this.studentAnswers[questionId] = optionLetter;
  }

  submitExamScript(): void {
    if (this.quizQuestions.length === 0) return;

    let correctCount = 0;
    this.quizQuestions.forEach(q => {
      const selected = this.studentAnswers[q.questionId];
      if (selected && selected.trim().toUpperCase() === q.correctOption.trim().toUpperCase()) {
        correctCount++;
      }
    });

    this.quizScore = Math.round((correctCount / this.quizQuestions.length) * 100);
    this.quizPassed = this.quizScore >= (this.quizProfile?.minimumPassingScore || 70);
    this.hasSubmittedQuiz = true;

    const recordPayload = {
      internshipId: this.internshipId,
      score: this.quizScore,
      passed: this.quizPassed
    };
    
    this.http.post(`${this.baseUrl}/admin/assessments/submit-score`, recordPayload, { headers: this.getAuthHeaders() }).subscribe();
  }

  // 🟢 NEW ACTION HANDLER: TRIGGERS APPLICATION COMPLETION SWITCH OVER STATE FOR ADMIN FORWARDING
  submitFinalPlacementCompletion() {
    if (!this.internshipId) return;

    this.isSubmittingCompletion = true;
    this.http.put(`${this.baseUrl}/admin/applications/complete-by-student/track/${this.internshipId}`, {}, { headers: this.getAuthHeaders() }).subscribe({
      next: () => {
        this.isSubmittingCompletion = false;
        this.completionSuccessMessage = 'Placement application completed! Registry notified successfully.';
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.isSubmittingCompletion = false;
        console.error('Failed to report completion metrics.', err);
      }
    });
  }

  resetQuizState() {
    this.quizProfile = null;
    this.quizQuestions = [];
    this.studentAnswers = {};
    this.quizScore = null;
    this.quizPassed = null;
    this.hasSubmittedQuiz = false;
    this.completionSuccessMessage = '';
  }

  get currentChapters(): any[] {
    return this.internshipId ? (this.trackChaptersMap[this.internshipId] || []) : [];
  }

  get currentProgress(): number {
    return this.internshipId ? (this.trackProgressMap[this.internshipId] || 0) : 0;
  }

  get selectedInternshipTitle(): string {
    const active = this.acceptedInternships.find(a => a.internship?.internshipId === this.internshipId);
    return active ? active.internship.title : 'Selected Placement Track';
  }

  logout() { 
    this.authService.logout(); 
    this.router.navigate(['/login']); 
  }
}