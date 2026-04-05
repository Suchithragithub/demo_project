import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { EnrollmentService, PrintableEnrollmentDetails } from '../../core/services/enrollment.service';
import { CourseEnroll } from '../../core/models/course-enroll.model';
import { Student } from '../../core/models/student.model';
import { Course } from '../../core/models/course.model';
import { Session } from '../../core/models/session.model';
import { Department } from '../../core/models/department.model';
import { Level } from '../../core/models/level.model';
import { Semester } from '../../core/models/semester.model';

interface EnrollmentPrintData {
  student: Student;
  enrollments: Array<{
    enrollment: CourseEnroll;
    course: Course;
    session: Session;
    department: Department;
    level: Level;
    semester: Semester;
  }>;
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
  printData = signal<PrintableEnrollmentDetails | null>(null);
  regno = signal<string>('');
  today = new Date(); // <-- add this

  ngOnInit(): void {
    const regnoParam = this.route.snapshot.paramMap.get('regno');
    if (regnoParam) {
      this.regno.set(regnoParam);
      this.loadPrintData(regnoParam);
    } else {
      this.error.set('Registration number is required');
    }
  }

  loadPrintData(regno: string): void {
    this.loading.set(true);
    this.error.set(null);

    this.enrollmentService.getPrintableEnrollment(regno).subscribe({
      next: (data: PrintableEnrollmentDetails) => {
        this.printData.set(data);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set(err.error?.message || 'Failed to load enrollment details');
        this.loading.set(false);
      }
    });
  }

  printPage(): void {
    window.print();
  }

  goBack(): void {
    this.router.navigate(['/enroll-history']);
  }
}
