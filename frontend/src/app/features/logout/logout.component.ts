import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { StudentManagementService } from '../../core/services/student-management.service';

@Component({
  selector: 'app-logout',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './logout.component.html',
  styleUrls: ['./logout.component.scss']
})
export class LogoutComponent implements OnInit {
  private studentManagementService = inject(StudentManagementService);
  private router = inject(Router);

  loading = signal(false);
  error = signal<string | null>(null);
  logoutSuccess = signal(false);

  ngOnInit(): void {
    this.performLogout();
  }

  performLogout(): void {
    this.loading.set(true);
    this.error.set(null);

    // Get student registration number from session/local storage
    const studentRegno = sessionStorage.getItem('studentRegno') || localStorage.getItem('studentRegno');

    if (!studentRegno) {
      // If no student is logged in, redirect to login
      this.clearSessionAndRedirect();
      return;
    }

    // Call the logout API to update userlog with logout timestamp
    this.studentManagementService.logoutStudent(studentRegno).subscribe({
      next: (response: any) => {
        this.loading.set(false);
        this.logoutSuccess.set(true);
        
        // Clear session data after successful logout
        setTimeout(() => {
          this.clearSessionAndRedirect();
        }, 2000);
      },
      error: (err: any) => {
        this.loading.set(false);
        this.error.set('Logout failed. Please try again.');
        console.error('Logout error:', err);
        
        // Even if API fails, clear session and redirect after delay
        setTimeout(() => {
          this.clearSessionAndRedirect();
        }, 3000);
      }
    });
  }

  private clearSessionAndRedirect(): void {
    // Clear all session data
    sessionStorage.clear();
    localStorage.removeItem('studentRegno');
    localStorage.removeItem('studentName');
    localStorage.removeItem('authToken');
    
    // Redirect to login page
    this.router.navigate(['/login']);
  }
}
