import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { EnrollmentService } from '../../core/services/enrollment.service';
import { CourseEnroll } from '../../core/models/course-enroll.model';
import { Course } from '../../core/models/course.model';
import { Session } from '../../core/models/session.model';
import { Department } from '../../core/models/department.model';
import { Level } from '../../core/models/level.model';
import { Semester } from '../../core/models/semester.model';

interface EnrollmentHistoryItem extends CourseEnroll {
  course?: Course;
  session?: Session;
  department?: Department;
  level?: Level;
  semester?: Semester;
}

@Component({
  selector: 'app-enroll-history',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './enroll-history.component.html',
  styleUrls: ['./enroll-history.component.scss']
})
export class EnrollHistoryComponent implements OnInit {
  private enrollmentService = inject(EnrollmentService);
  private router = inject(Router);

  loading = signal(false);
  error = signal<string | null>(null);
  enrollmentHistory = signal<EnrollmentHistoryItem[]>([]);
  studentRegno = signal<string>('');

  ngOnInit(): void {
    this.loadEnrollmentHistory();
  }

  loadEnrollmentHistory(): void {
    const regno = this.getStudentRegno();
    if (!regno) {
      this.error.set('Student registration number not found. Please login again.');
      return;
    }

    this.studentRegno.set(regno);
    this.loading.set(true);
    this.error.set(null);

    this.enrollmentService.getEnrollmentHistory(regno).subscribe({
      next: (data: any) => {
        this.enrollmentHistory.set(data);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load enrollment history. Please try again.');
        this.loading.set(false);
        console.error('Error loading enrollment history:', err);
      }
    });
  }

  private getStudentRegno(): string {
    // Get from session storage or local storage
    return sessionStorage.getItem('studentRegno') || localStorage.getItem('studentRegno') || '';
  }

  printHistory(): void {
    window.print();
  }
}
