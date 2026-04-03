import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { inject } from '@angular/core';
import { EnrollmentService } from '../../../core/services/enrollment.service';
import { CourseEnroll } from '../../../core/models/course-enroll.model';
import { Student } from '../../../core/models/student.model';
import { Course } from '../../../core/models/course.model';
import { Session } from '../../../core/models/session.model';
import { Department } from '../../../core/models/department.model';
import { Level } from '../../../core/models/level.model';
import { Semester } from '../../../core/models/semester.model';

interface EnrollmentHistoryRecord {
  enrollment: CourseEnroll;
  student?: Student;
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

  enrollmentHistory = signal<EnrollmentHistoryRecord[]>([]);
  filteredHistory = signal<EnrollmentHistoryRecord[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  searchTerm = signal('');

  ngOnInit(): void {
    this.loadEnrollmentHistory();
  }

  loadEnrollmentHistory(): void {
    this.loading.set(true);
    this.error.set(null);

    this.enrollmentService.getEnrollmentHistory().subscribe({
      next: (data: EnrollmentHistoryRecord[]) => {
        this.enrollmentHistory.set(data);
        this.filteredHistory.set(data);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load enrollment history. Please try again.');
        this.loading.set(false);
        console.error('Error loading enrollment history:', err);
      }
    });
  }

  onSearch(event: Event): void {
    const input = event.target as HTMLInputElement;
    const term = input.value.toLowerCase();
    this.searchTerm.set(term);

    if (!term) {
      this.filteredHistory.set(this.enrollmentHistory());
      return;
    }

    const filtered = this.enrollmentHistory().filter(record => {
      const studentName = record.student?.studentName?.toLowerCase() || '';
      const studentRegno = record.student?.studentRegno?.toLowerCase() || '';
      const courseName = record.course?.courseName?.toLowerCase() || '';
      const courseCode = record.course?.courseCode?.toLowerCase() || '';
      const departmentName = record.department?.departmentName?.toLowerCase() || '';
      const sessionName = record.session?.sessionName?.toLowerCase() || '';

      return studentName.includes(term) ||
             studentRegno.includes(term) ||
             courseName.includes(term) ||
             courseCode.includes(term) ||
             departmentName.includes(term) ||
             sessionName.includes(term);
    });

    this.filteredHistory.set(filtered);
  }

  printEnrollment(enrollmentId: number): void {
    window.open(`/admin/print-enrollment/${enrollmentId}`, '_blank');
  }

  formatDate(dateString?: string): string {
    if (!dateString) return 'N/A';
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: 'numeric' });
  }
}