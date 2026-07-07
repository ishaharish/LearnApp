import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private base = 'http://localhost:5218/api';

  constructor(private http: HttpClient) {}

  // Dashboard
  getStats(): Observable<any> { return this.http.get(`${this.base}/admin/dashboard-stats`); }

  // Internships
  getAllInternships(): Observable<any>           { return this.http.get(`${this.base}/internship`); }
  createInternship(data: any): Observable<any>  { return this.http.post(`${this.base}/internship`, data); }
  updateInternship(id: number, data: any): Observable<any> { return this.http.put(`${this.base}/internship/${id}`, data); }
  deleteInternship(id: number): Observable<any> { return this.http.delete(`${this.base}/internship/${id}`); }

  // Applications
  getApplications(status?: string): Observable<any> {
    const params = status ? new HttpParams().set('status', status) : undefined;
    return this.http.get(`${this.base}/admin/applications`, { params });
  }
  acceptApplication(id: number): Observable<any>  { return this.http.put(`${this.base}/admin/applications/${id}/accept`, {}); }
  rejectApplication(id: number): Observable<any>  { return this.http.put(`${this.base}/admin/applications/${id}/reject`, {}); }
  issueCertificate(id: number, data: any): Observable<any> { return this.http.put(`${this.base}/admin/applications/${id}/complete`, data); }

  // Materials
  getMaterials(internshipId: number): Observable<any> { return this.http.get(`${this.base}/admin/materials/${internshipId}`); }
  addMaterial(data: any): Observable<any>             { return this.http.post(`${this.base}/admin/materials`, data); }
  deleteMaterial(id: number): Observable<any>         { return this.http.delete(`${this.base}/admin/materials/${id}`); }

  // Feedback
  openFeedback(internshipId: number): Observable<any>  { return this.http.post(`${this.base}/admin/feedback-form/${internshipId}/open`, {}); }
  closeFeedback(internshipId: number): Observable<any> { return this.http.post(`${this.base}/admin/feedback-form/${internshipId}/close`, {}); }
  getFeedback(internshipId: number): Observable<any>   { return this.http.get(`${this.base}/admin/feedback/${internshipId}`); }

  // Students
  getStudents(): Observable<any> { return this.http.get(`${this.base}/admin/students`); }
}
