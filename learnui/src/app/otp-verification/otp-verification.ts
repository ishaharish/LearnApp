import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-otp-verification',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './otp-verification.html',
  styleUrl: './otp-verification.css'
})
export class OtpVerificationComponent implements OnInit, OnDestroy {
  otpForm: FormGroup;
  email = '';
  isLoading = false;
  isResending = false;
  errorMessage = '';
  successMessage = '';
  resendCooldown = 0;
  private timer: any;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.otpForm = this.fb.group({ otpCode: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(6)]] });
  }

  ngOnInit() {
    this.email = this.route.snapshot.queryParamMap.get('email') || '';
    if (!this.email) this.router.navigate(['/register']);
  }

  onSubmit() {
    if (this.otpForm.invalid) { this.otpForm.markAllAsTouched(); return; }
    this.isLoading = true;
    this.errorMessage = '';

    this.authService.verifyOtp(this.email, this.otpForm.value.otpCode).subscribe({
      next: () => {
        this.isLoading = false;
        this.successMessage = 'Email verified! Redirecting to login...';
        setTimeout(() => this.router.navigate(['/login'], { queryParams: { verified: 'true' } }), 1500);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = err.error?.message || 'Invalid OTP. Please try again.';
      }
    });
  }

  resendOtp() {
    if (this.resendCooldown > 0) return;
    this.isResending = true;
    this.errorMessage = '';

    this.authService.resendOtp(this.email).subscribe({
      next: () => {
        this.isResending = false;
        this.successMessage = 'A new OTP has been sent!';
        this.startCooldown();
        setTimeout(() => this.successMessage = '', 3000);
      },
      error: (err) => {
        this.isResending = false;
        this.errorMessage = err.error?.message || 'Failed to resend OTP.';
      }
    });
  }

  startCooldown() {
    this.resendCooldown = 60;
    this.timer = setInterval(() => {
      this.resendCooldown--;
      if (this.resendCooldown <= 0) clearInterval(this.timer);
    }, 1000);
  }

  ngOnDestroy() { if (this.timer) clearInterval(this.timer); }
}
