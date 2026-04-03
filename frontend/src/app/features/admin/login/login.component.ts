import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormGroup, FormControl, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AdminService } from '../../../core/services/admin.service';
import { Admin } from '../../../core/models/admin.model';

@Component({
  selector: 'app-admin-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {
  private adminService = inject(AdminService);
  private router = inject(Router);

  loading = signal(false);
  error = signal<string | null>(null);

  loginForm = new FormGroup({
    username: new FormControl('', [Validators.required]),
    password: new FormControl('', [Validators.required])
  });

  ngOnInit(): void {
    // Check if already logged in
    const adminSession = sessionStorage.getItem('adminSession');
    if (adminSession) {
      this.router.navigate(['/admin/dashboard']);
    }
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

    const credentials: Partial<Admin> = {
      username: this.loginForm.value.username || '',
      password: this.loginForm.value.password || ''
    };

    this.adminService.login(credentials).subscribe({
      next: (response: any) => {
        this.loading.set(false);
        if (response && response.success) {
          // Store admin session
          sessionStorage.setItem('adminSession', JSON.stringify({
            id: response.admin?.id,
            username: response.admin?.username,
            loginTime: new Date().toISOString()
          }));
          // Navigate to admin dashboard
          this.router.navigate(['/admin/dashboard']);
        } else {
          this.error.set(response?.message || 'Invalid username or password');
        }
      },
      error: (err: any) => {
        this.loading.set(false);
        this.error.set('Login failed. Please check your credentials and try again.');
        console.error('Login error:', err);
      }
    });
  }

  get username() {
    return this.loginForm.get('username');
  }

  get password() {
    return this.loginForm.get('password');
  }
}