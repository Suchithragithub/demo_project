import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormGroup, FormControl, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AdminService } from '../../../core/services/admin.service';

interface ChangePasswordForm {
  cpass: FormControl<string | null>;
  newpass: FormControl<string | null>;
  confirmpass: FormControl<string | null>;
}

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './change-password.component.html',
  styleUrls: ['./change-password.component.scss']
})
export class ChangePasswordComponent implements OnInit {
  private adminService = inject(AdminService);
  private router = inject(Router);

  loading = signal(false);
  error = signal<string | null>(null);
  success = signal<string | null>(null);

  form: FormGroup<ChangePasswordForm>;

  constructor() {
    this.form = new FormGroup<ChangePasswordForm>({
      cpass: new FormControl('', [Validators.required]),
      newpass: new FormControl('', [Validators.required, Validators.minLength(6)]),
      confirmpass: new FormControl('', [Validators.required])
    });
  }

  ngOnInit(): void {
    // No initial data loading required for password change form
  }

  onSubmit(): void {
    if (this.form.invalid) {
      Object.keys(this.form.controls).forEach(key => {
        this.form.get(key)?.markAsTouched();
      });
      return;
    }

    const cpass = this.form.value.cpass;
    const newpass = this.form.value.newpass;
    const confirmpass = this.form.value.confirmpass;

    // Validate new password and confirm password match
    if (newpass !== confirmpass) {
      this.error.set('New password and confirm password do not match');
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.success.set(null);

    // First verify current password
    this.adminService.verifyPassword({ password: cpass }).subscribe({
      next: (verifyResponse: any) => {
        if (verifyResponse.success) {
          // Current password is correct, proceed to update
          this.adminService.updatePassword({ 
            currentPassword: cpass,
            newPassword: newpass 
          }).subscribe({
            next: (updateResponse: any) => {
              this.loading.set(false);
              if (updateResponse.success) {
                this.success.set('Password changed successfully');
                this.form.reset();
                // Optionally redirect to dashboard after a delay
                setTimeout(() => {
                  this.router.navigate(['/admin/dashboard']);
                }, 2000);
              } else {
                this.error.set(updateResponse.message || 'Failed to update password');
              }
            },
            error: (err: any) => {
              this.loading.set(false);
              this.error.set('An error occurred while updating password');
              console.error('Update password error:', err);
            }
          });
        } else {
          this.loading.set(false);
          this.error.set('Current password is incorrect');
        }
      },
      error: (err: any) => {
        this.loading.set(false);
        this.error.set('An error occurred while verifying current password');
        console.error('Verify password error:', err);
      }
    });
  }

  getFieldError(fieldName: keyof ChangePasswordForm): string | null {
    const field = this.form.get(fieldName);
    if (field?.invalid && field?.touched) {
      if (field.errors?.['required']) {
        return 'This field is required';
      }
      if (field.errors?.['minlength']) {
        return 'Password must be at least 6 characters';
      }
    }
    return null;
  }
}
