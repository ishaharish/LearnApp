import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class LoginComponent implements OnInit {
  loginForm: FormGroup;
  errorMessage: string = '';
  successMessage: string = '';
  isLoading = false;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.loginForm = this.fb.group({
      email:    ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      if (params['registered'] === 'true') {
        this.successMessage = 'Account created! Please sign in.';
      }
      if (params['verified'] === 'true') {
        this.successMessage = 'Email verified! You can now sign in.';
      }
    });
  }

  onSubmit() {
    if (this.isLoading) return;           // prevent double-submit
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.authService.login(this.loginForm.value).subscribe({
      next: (response: any) => {
        console.log('Login response:', response);
        this.isLoading = false;
        if (response?.role === 'Admin') {
          this.router.navigate(['/admin/dashboard']);
        } else {
          this.router.navigate(['/student-dashboard']);
        }
      },
      error: (err: any) => {
        console.error('Login error:', err);
        this.isLoading = false;
        if (err.error?.requiresOtp) {
          this.router.navigate(['/verify-otp'], { queryParams: { email: err.error.email } });
        } else if (err.status === 0) {
          this.errorMessage = 'Cannot reach the server. Make sure the backend is running on port 5218.';
        } else {
          this.errorMessage = err.error?.message || 'Invalid email or password.';
        }
      }
    });
  }
}