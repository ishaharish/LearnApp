import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class RegisterComponent {
  registerForm: FormGroup;
  isLoading = false;
  errorMessage = '';

  branches = [
    'Computer Science & Engineering', 'Information Technology',
    'Electronics & Communication', 'Electrical & Electronics',
    'Mechanical Engineering', 'Civil Engineering',
    'Artificial Intelligence & ML', 'Data Science', 'Other'
  ];

  years = [1, 2, 3, 4];

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
    this.registerForm = this.fb.group({
      fullName:   ['', [Validators.required, Validators.minLength(2)]],
      email:      ['', [Validators.required, Validators.email]],
      password:   ['', [Validators.required, Validators.minLength(6)]],
      college:    ['', Validators.required],
      department: ['Computer Science & Engineering', Validators.required],
      year:       [1, Validators.required],
      cgpa:       [null, [Validators.required, Validators.min(0), Validators.max(10)]],
      backlogs:   [0,    [Validators.required, Validators.min(0)]]
    });
  }

  onSubmit() {
    if (this.registerForm.invalid) { this.registerForm.markAllAsTouched(); return; }
    this.isLoading = true;
    this.errorMessage = '';

    this.authService.register(this.registerForm.value).subscribe({
      next: (response) => {
        this.isLoading = false;
        if (response?.requiresOtp === false) {
          // SMTP not configured — auto-verified, go straight to login
          this.router.navigate(['/login'], { queryParams: { registered: 'true' } });
        } else {
          // SMTP configured — go to OTP verification
          this.router.navigate(['/verify-otp'], { queryParams: { email: this.registerForm.value.email } });
        }
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = err.error?.message || 'Registration failed. Please try again.';
      }
    });
  }

  f(name: string) { return this.registerForm.get(name); }
}