import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { EnrollmentService } from '../../../core/services/enrollment.service';
import { CourseEnroll } from '../../../core/models/course-enroll.model';
import { Student } from '../../../core/models/student.model';
import { Course } from '../../../core/models/course.model';
import { Department } from '../../../core/models/department.model';
import { Level } from '../../../core/models/level.model';
import { Semester } from '../../../core/models/semester.model';
import { Session } from '../../../core/models/session.model';

interface EnrollmentDetail extends CourseEnroll {
  student?: Student;
  course?: Course;
  department?: Department;
  level?: Level;
  semester?: Semester;
  session?: Session;
}

@Component({
  selector: 'app-print',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './print.component.html',
  styleUrls: ['./print.component.scss']
})
export class PrintComponent implements OnInit {
  private enrollmentService = inject(EnrollmentService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  loading = signal(false);
  error = signal<string | null>(null);
  enrollments = signal<EnrollmentDetail[]>([]);
  courseInfo = signal<Course | null>(null);
  courseId = signal<number | null>(null);

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      const cid = params['cid'];
      if (cid) {
        this.courseId.set(Number(cid));
        this.loadEnrollmentData(Number(cid));
      } else {
        this.error.set('Course ID is required');
      }
    });
  }

  loadEnrollmentData(courseId: number): void {
    this.loading.set(true);
    this.error.set(null);

    this.enrollmentService.getPrintableCourseEnrollment(courseId).subscribe({
      next: (response: any) => {
        if (response && response.enrollments) {
          this.enrollments.set(response.enrollments);
          if (response.course) {
            this.courseInfo.set(response.course);
          }
        } else {
          this.enrollments.set([]);
        }
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load enrollment data. Please try again.');
        this.loading.set(false);
        console.error('Error loading enrollment data:', err);
      }
    });
  }

  printPage(): void {
    window.print();
  }

  goBack(): void {
    this.router.navigate(['/admin/enroll-history']);
  }
}
