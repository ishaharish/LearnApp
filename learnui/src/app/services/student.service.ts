import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class StudentService {
  private base    = 'http://localhost:5218/api/studentprofile';
  private pubBase = 'http://localhost:5218/api/internship';
  private progBase = 'http://localhost:5218/api/progress'; 

  constructor(private http: HttpClient) {}

  // ── Profile ────────────────────────────────────────────────────────────
  getProfile(): Observable<any>              { return this.http.get(`${this.base}/profile`); }
  updateProfile(data: any): Observable<any>  { return this.http.put(`${this.base}/profile`, data); }

  // ── Internships (public endpoint — no auth required for listing) ───────
  getAllInternships(): Observable<any>        { return this.http.get(this.pubBase); }
  getEligibleInternships(): Observable<any>  { return this.http.get(this.pubBase); }

  // ── Applications ───────────────────────────────────────────────────────
  apply(internshipId: number): Observable<any>      { return this.http.post(`${this.base}/apply/${internshipId}`, {}); }
  getMyApplications(): Observable<any>               { return this.http.get(`${this.base}/applications`); }

  // ── Materials ──────────────────────────────────────────────────────────
  getMaterials(internshipId: number): Observable<any>       { return this.http.get(`${this.base}/materials/${internshipId}`); }

  // ── Feedback ───────────────────────────────────────────────────────────
  getFeedbackStatus(internshipId: number): Observable<any>  { return this.http.get(`${this.base}/feedback-status/${internshipId}`); }
  
  // 🟢 FIXED ENDPOINT PATHWAY: Redirects traffic away from studentprofile directly onto your working Admin controller pipeline
  submitFeedback(data: any): Observable<any> {
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${localStorage.getItem('token')}`
    });
    return this.http.post('http://localhost:5218/api/Admin/feedback/submit', data, { headers });
  }

  // ── 🚀 Progress Tracking ────────────────────────────────
  toggleChapterProgress(studentId: number, materialId: number): Observable<any> {
    return this.http.post(`${this.progBase}/toggle`, { studentId, materialId });
  }

  getTrackPercentage(studentId: number, internshipId: number): Observable<{ progressPercentage: number }> {
    return this.http.get<{ progressPercentage: number }>(`${this.progBase}/percentage/${studentId}/${internshipId}`);
  }
}