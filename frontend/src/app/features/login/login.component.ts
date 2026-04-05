import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { StudentManagementService } from '../../core/services/student-management.service';
import { Student } from '../../core/models/student.model';
import { UserLog } from '../../core/models/user-log.model';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private studentManagementService = inject(StudentManagementService);

  loginForm!: FormGroup;
  loading = signal(false);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.initializeForm();
  }

  private initializeForm(): void {
    this.loginForm = this.fb.group({
      regno: ['', [Validators.required]],
      password: ['', [Validators.required]]
    });
  }

  onSubmit(): void {
    if (this.loginForm.invalid) {
      Object.keys(this.loginForm.controls).forEach(key => {
        this.loginForm.get(key)?.markAsTouched();
      });
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const loginData = {
      regno: this.loginForm.value.regno,
      password: this.loginForm.value.password
    };

    this.studentManagementService.login(loginData).subscribe({
      next: (response: any) => {
        if (response && response.success) {
          // Store student data in session/local storage
          if (response.student) {
            localStorage.setItem('studentRegno', response.student.studentRegno);
            localStorage.setItem('studentName', response.student.studentName || '');
            localStorage.setItem('isLoggedIn', 'true');
          }

          // Log the user activity
          this.logUserActivity(loginData.regno);

          // Navigate to dashboard or home
          this.router.navigate(['/dashboard']);
        } else {
          this.error.set(response.message || 'Invalid credentials. Please try again.');
          this.loading.set(false);
        }
      },
      error: (err: any) => {
        console.error('Login error:', err);
        this.error.set('Invalid Registration Number or Password. Please try again.');
        this.loading.set(false);
      }
    });
  }

  private logUserActivity(regno: string): void {
    const userLogData: Partial<UserLog> = {
      studentRegno: regno,
      userip: this.getUserIP(),
      loginTime: new Date().toISOString(),
      status: 1
    };

    // Corrected method call here
    this.studentManagementService.logUserActivity(userLogData).subscribe({
      next: () => {
        console.log('User activity logged successfully');
      },
      error: (err: any) => {
        console.error('Error logging user activity:', err);
        // Don't block login if logging fails
      },
      complete: () => {
        this.loading.set(false);
      }
    });
  }

  private getUserIP(): string {
    // In a real application, you would get this from the server
    // For now, return a placeholder
    return 'client-ip';
  }

  getFieldError(fieldName: string): string {
    const field = this.loginForm.get(fieldName);
    if (field?.hasError('required') && field?.touched) {
      return `${fieldName === 'regno' ? 'Registration Number' : 'Password'} is required`;
    }
    return '';
  }
}