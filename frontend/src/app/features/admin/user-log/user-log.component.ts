import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { StudentManagementService } from '../../../core/services/student-management.service';
import { UserLog } from '../../../core/models/user-log.model';
import { inject } from '@angular/core';

@Component({
  selector: 'app-user-log',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './user-log.component.html',
  styleUrls: ['./user-log.component.scss']
})
export class UserLogComponent implements OnInit {
  private studentManagementService = inject(StudentManagementService);

  userLogs = signal<UserLog[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.loadUserLogs();
  }

  loadUserLogs(): void {
    this.loading.set(true);
    this.error.set(null);

    this.studentManagementService.getUserLogs().subscribe({
      next: (logs: any) => {
        this.userLogs.set(logs);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load user activity logs. Please try again.');
        this.loading.set(false);
        console.error('Error loading user logs:', err);
      }
    });
  }

  formatDateTime(dateTime: string | undefined): string {
    if (!dateTime) return 'N/A';
    const date = new Date(dateTime);
    return date.toLocaleString('en-US', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit'
    });
  }

  getStatusText(status: number | undefined): string {
    if (status === undefined || status === null) return 'Unknown';
    return status === 1 ? 'Active' : 'Logged Out';
  }

  getStatusClass(status: number | undefined): string {
    if (status === undefined || status === null) return 'label-default';
    return status === 1 ? 'label-success' : 'label-danger';
  }
}
