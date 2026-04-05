import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { AdminService } from '../../../core/services/admin.service';

@Component({
  selector: 'app-admin-logout',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './logout.component.html',
  styleUrls: ['./logout.component.scss']
})
export class LogoutComponent implements OnInit {
  private readonly adminService = inject(AdminService);
  private readonly router = inject(Router);

  loading = signal(false);
  error = signal<string | null>(null);
  logoutMessage = signal<string>('');
  currentYear = new Date().getFullYear();
  

  ngOnInit(): void {
    this.performLogout();
  }

  private performLogout(): void {
    this.loading.set(true);
    this.error.set(null);

    // Clear admin session data
    this.adminService.logout().subscribe({
      next: () => {
        this.loading.set(false);
        this.logoutMessage.set('You have been successfully logged out.');
        
        // Clear any stored authentication tokens or session data
        localStorage.removeItem('adminToken');
        localStorage.removeItem('adminSession');
        sessionStorage.clear();
        
        // Redirect to admin login page after a short delay
        setTimeout(() => {
          this.router.navigate(['/admin/login']);
        }, 2000);
      },
      error: (err: any) => {
        this.loading.set(false);
        this.error.set('An error occurred during logout. Please try again.');
        console.error('Logout error:', err);
        
        // Even on error, clear local data and redirect
        localStorage.removeItem('adminToken');
        localStorage.removeItem('adminSession');
        sessionStorage.clear();
        
        setTimeout(() => {
          this.router.navigate(['/admin/login']);
        }, 3000);
      }
    });
  }

  redirectToLogin(): void {
    this.router.navigate(['/admin/login']);
  }
}