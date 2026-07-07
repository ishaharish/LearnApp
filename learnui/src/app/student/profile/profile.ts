import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { StudentService } from '../../services/student.service';
import { AuthService } from '../../auth.service';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './profile.html'
})
export class ProfileComponent implements OnInit {
  userName = '';
  profileForm: FormGroup;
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
    this.profileForm = this.fb.group({
      fullName:   ['', Validators.required],
      college:    ['', Validators.required],
      department: ['', Validators.required],
      year:       [1, [Validators.required, Validators.min(1), Validators.max(6)]],
      cgpa:       [null, [Validators.min(0), Validators.max(10)]],
      backlogs:   [0,  [Validators.min(0)]]
    });
  }

  ngOnInit() {
    this.userName = this.authService.getUserName() || 'Student';
    this.studentService.getProfile().subscribe({
      next: (data: any) => {
        this.profileForm.patchValue({
          fullName:   data.fullName,
          college:    data.college,
          department: data.department,
          year:       data.year,
          cgpa:       data.cgpa,
          backlogs:   data.backlogs
        });
        this.isLoading = false;
      },
      error: () => { this.isLoading = false; }
    });
  }

  onSave() {
    if (this.profileForm.invalid) { this.profileForm.markAllAsTouched(); return; }
    this.isSaving = true;
    this.studentService.updateProfile(this.profileForm.value).subscribe({
      next: () => {
        this.isSaving = false;
        this.successMsg = 'Profile updated successfully!';
        setTimeout(() => this.successMsg = '', 3000);
      },
      error: (err: any) => {
        this.isSaving = false;
        this.errorMsg = err.error?.message || 'Failed to update profile.';
      }
    });
  }

  logout() { this.authService.logout(); this.router.navigate(['/login']); }
}
