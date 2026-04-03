import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormGroup, FormControl, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { StudentManagementService } from '../../core/services/student-management.service';

interface ChangePasswordForm {
  cpass: FormControl<string>;
  newpass: FormControl<string>;
}

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './change-password.component.html',
  styleUrls: ['./change-password.component.scss']
})
export class ChangePasswordComponent implements OnInit {
  private studentManagementService = inject(StudentManagementService);
  private router = inject(Router);

  loading = signal(false);
  error = signal<string | null>(null);
  success = signal<string | null>(null);
  studentRegno = signal<string>('');

  changePasswordForm: FormGroup<ChangePasswordForm>;

  constructor() {
    this.changePasswordForm = new FormGroup<ChangePasswordForm>({
      cpass: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
      newpass: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(6)] })
    });
  }

  ngOnInit(): void {
    // Get student regno from session/auth service
    const storedRegno = sessionStorage.getItem('studentRegno') || localStorage.getItem('studentRegno');
    if (storedRegno) {
      this.studentRegno.set(storedRegno);
    } else {
      this.error.set('Student registration number not found. Please login again.');
      setTimeout(() => {
        this.router.navigate(['/login']);
      }, 2000);
    }
  }

  async onSubmit(): Promise<void> {
    if (this.changePasswordForm.invalid) {
      Object.keys(this.changePasswordForm.controls).forEach(key => {
        this.changePasswordForm.get(key)?.markAsTouched();
      });
      return;
    }

    const regno = this.studentRegno();
    if (!regno) {
      this.error.set('Student registration number not found.');
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.success.set(null);

    try {
      const formValue = this.changePasswordForm.getRawValue();
      
      // First verify current password
      const verifyResponse = await this.studentManagementService.verifyStudentPassword(regno, formValue.cpass);
      
      if (!verifyResponse || !verifyResponse.valid) {
        this.error.set('Current password is incorrect.');
        this.loading.set(false);
        return;
      }

      // Update password
      await this.studentManagementService.updateStudentPassword(regno, formValue.newpass);
      
      this.success.set('Password changed successfully!');
      this.changePasswordForm.reset();
      
      setTimeout(() => {
        this.router.navigate(['/my-profile']);
      }, 2000);
    } catch (err: any) {
      this.error.set(err?.error?.message || 'Failed to change password. Please try again.');
    } finally {
      this.loading.set(false);
    }
  }

  getFieldError(fieldName: keyof ChangePasswordForm): string {
    const control = this.changePasswordForm.get(fieldName);
    if (control?.hasError('required') && control?.touched) {
      return 'This field is required';
    }
    if (control?.hasError('minlength') && control?.touched) {
      return 'Password must be at least 6 characters';
    }
    return '';
  }
}
