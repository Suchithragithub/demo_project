import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { inject } from '@angular/core';
import { Student } from '../../../models/student.model';
import { StudentManagementService } from '../../../services/student-management.service';

@Component({
  selector: 'app-manage-students',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './manage-students.component.html',
  styleUrls: ['./manage-students.component.scss']
})
export class ManageStudentsComponent implements OnInit {
  private studentManagementService = inject(StudentManagementService);
  private router = inject(Router);

  students = signal<Student[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents(): void {
    this.loading.set(true);
    this.error.set(null);

    this.studentManagementService.getStudents().subscribe({
      next: (data: any) => {
        this.students.set(data);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load students. Please try again.');
        this.loading.set(false);
        console.error('Error loading students:', err);
      }
    });
  }

  deleteStudent(regno: string): void {
    if (!confirm('Are you sure you want to delete this student? This action cannot be undone.')) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    this.studentManagementService.deleteStudent(regno).subscribe({
      next: () => {
        this.successMessage.set('Student deleted successfully.');
        this.loadStudents();
      },
      error: (err: any) => {
        this.error.set('Failed to delete student. Please try again.');
        this.loading.set(false);
        console.error('Error deleting student:', err);
      }
    });
  }

  resetPassword(regno: string): void {
    if (!confirm('Are you sure you want to reset this student\'s password to default?')) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    this.studentManagementService.resetStudentPassword(regno).subscribe({
      next: () => {
        this.successMessage.set('Password reset successfully.');
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to reset password. Please try again.');
        this.loading.set(false);
        console.error('Error resetting password:', err);
      }
    });
  }

  editStudent(regno: string): void {
    this.router.navigate(['/admin/edit-student-profile', regno]);
  }

  viewEnrollments(regno: string): void {
    this.router.navigate(['/admin/enroll-history'], { queryParams: { regno } });
  }
}