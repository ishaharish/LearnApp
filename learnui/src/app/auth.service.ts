import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = 'http://localhost:5218/api/auth';

  constructor(private http: HttpClient) {}

  // Safe storage helpers that fall back to sessionStorage if localStorage is blocked
  private setItem(key: string, value: string): void {
    try {
      localStorage.setItem(key, value);
    } catch {
      sessionStorage.setItem(key, value);
    }
  }

  private getItem(key: string): string | null {
    try {
      return localStorage.getItem(key) ?? sessionStorage.getItem(key);
    } catch {
      return sessionStorage.getItem(key);
    }
  }

  private clear(): void {
    try { localStorage.clear(); } catch { /* ignore */ }
    try { sessionStorage.clear(); } catch { /* ignore */ }
  }

  register(userData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, userData);
  }

  verifyOtp(email: string, otpCode: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/verify-otp`, { email, otpCode });
  }

  resendOtp(email: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/resend-otp`, { email });
  }

  login(credentials: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/login`, credentials).pipe(
      tap((response: any) => {
        if (response?.token) {
          this.setItem('authToken', response.token);
          this.setItem('userRole',  response.role);
          this.setItem('userId',    response.userId.toString());
          this.setItem('userName',  response.name);
          this.setItem('userEmail', response.email);
        }
      })
    );
  }

  logout() {
    this.clear();
  }

  getRole(): string | null    { return this.getItem('userRole');  }
  getUserId(): number | null  {
    const id = this.getItem('userId');
    return id ? parseInt(id) : null;
  }
  getUserName(): string | null  { return this.getItem('userName');  }
  getUserEmail(): string | null { return this.getItem('userEmail'); }
  isAuthenticated(): boolean    { return !!this.getItem('authToken'); }
}