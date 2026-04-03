import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { StudentManagementService } from '../../core/services/student-management.service';
import { AcademicReferenceService } from '../../core/services/academic-reference.service';
import { CourseManagementService } from '../../core/services/course-management.service';
import { EnrollmentService } from '../../core/services/enrollment.service';
import { Session } from '../../core/models/session.model';
import { Department } from '../../core/models/department.model';
import { Level } from '../../core/models/level.model';
import { Semester } from '../../core/models/semester.model';
import { Course } from '../../core/models/course.model';
import { Student } from '../../core/models/student.model';
import { CourseEnroll } from '../../core/models/course-enroll.model';

@Component({
  selector: 'app-enroll',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './enroll.component.html',
  styleUrls: ['./enroll.component.scss']
})
export class EnrollComponent implements OnInit {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private studentManagementService = inject(StudentManagementService);
  private academicReferenceService = inject(AcademicReferenceService);
  private courseManagementService = inject(CourseManagementService);
  private enrollmentService = inject(EnrollmentService);

  enrollForm!: FormGroup;
  loading = signal(false);
  error = signal<string | null>(null);
  success = signal<string | null>(null);

  sessions = signal<Session[]>([]);
  departments = signal<Department[]>([]);
  levels = signal<Level[]>([]);
  semesters = signal<Semester[]>([]);
  courses = signal<Course[]>([]);
  student = signal<Student | null>(null);
  availabilityMessage = signal<string | null>(null);
  availabilityChecked = signal(false);

  ngOnInit(): void {
    this.initializeForm();
    this.loadReferenceData();
  }

  private initializeForm(): void {
    this.enrollForm = this.fb.group({
      studentregno: ['', Validators.required],
      Pincode: ['', Validators.required],
      session: ['', Validators.required],
      department: ['', Validators.required],
      level: ['', Validators.required],
      course: ['', Validators.required],
      sem: ['', Validators.required]
    });
  }

  private loadReferenceData(): void {
    this.loading.set(true);
    this.error.set(null);

    Promise.all([
      this.academicReferenceService.getSessions().toPromise(),
      this.academicReferenceService.getDepartments().toPromise(),
      this.academicReferenceService.getLevels().toPromise(),
      this.academicReferenceService.getSemesters().toPromise(),
      this.courseManagementService.getCourses().toPromise()
    ])
      .then(([sessions, departments, levels, semesters, courses]) => {
        this.sessions.set(sessions || []);
        this.departments.set(departments || []);
        this.levels.set(levels || []);
        this.semesters.set(semesters || []);
        this.courses.set(courses || []);
        this.loading.set(false);
      })
      .catch((err) => {
        this.error.set('Failed to load reference data. Please try again.');
        this.loading.set(false);
        console.error('Error loading reference data:', err);
      });
  }

  onRegnoBlur(): void {
    const regno = this.enrollForm.get('studentregno')?.value;
    if (regno) {
      this.loading.set(true);
      this.studentManagementService.getStudent(regno).subscribe({
        next: (studentData: any) => {
          this.student.set(studentData);
          this.loading.set(false);
        },
        error: (err: any) => {
          this.error.set('Student not found. Please check the registration number.');
          this.student.set(null);
          this.loading.set(false);
          console.error('Error fetching student:', err);
        }
      });
    }
  }

  checkAvailability(): void {
    if (this.enrollForm.invalid) {
      Object.keys(this.enrollForm.controls).forEach(key => {
        this.enrollForm.get(key)?.markAsTouched();
      });
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.availabilityMessage.set(null);
    this.availabilityChecked.set(false);

    const formValue = this.enrollForm.value;
    const checkData = {
      studentRegno: formValue.studentregno,
      sessionId: parseInt(formValue.session),
      departmentId: parseInt(formValue.department),
      levelId: parseInt(formValue.level),
      semesterId: parseInt(formValue.sem),
      courseId: parseInt(formValue.course),
      pincode: formValue.Pincode
    };

    this.enrollmentService.checkAvailability(checkData).subscribe({
      next: (response: any) => {
        this.loading.set(false);
        if (response.available) {
          this.availabilityMessage.set('Seat is available. You can proceed with enrollment.');
          this.availabilityChecked.set(true);
        } else {
          this.availabilityMessage.set(response.message || 'Enrollment not available.');
          this.availabilityChecked.set(false);
        }
      },
      error: (err: any) => {
        this.loading.set(false);
        this.error.set(err.error?.message || 'Failed to check availability. Please try again.');
        this.availabilityChecked.set(false);
        console.error('Error checking availability:', err);
      }
    });
  }

  onSubmit(): void {
    if (this.enrollForm.invalid) {
      Object.keys(this.enrollForm.controls).forEach(key => {
        this.enrollForm.get(key)?.markAsTouched();
      });
      return;
    }

    if (!this.availabilityChecked()) {
      this.error.set('Please check availability before enrolling.');
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.success.set(null);

    const formValue = this.enrollForm.value;
    const enrollData: Partial<CourseEnroll> = {
      studentRegno: formValue.studentregno,
      sessionId: parseInt(formValue.session),
      departmentId: parseInt(formValue.department),
      levelId: parseInt(formValue.level),
      semesterId: parseInt(formValue.sem),
      courseId: parseInt(formValue.course)
    };

    const enrollPayload = {
      ...enrollData,
      pincode: formValue.Pincode
    };

    this.enrollmentService.enroll(enrollPayload).subscribe({
      next: (response: any) => {
        this.loading.set(false);
        this.success.set('Course enrollment successful!');
        this.enrollForm.reset();
        this.availabilityChecked.set(false);
        this.availabilityMessage.set(null);
        this.student.set(null);
        setTimeout(() => {
          this.router.navigate(['/enroll-history']);
        }, 2000);
      },
      error: (err: any) => {
        this.loading.set(false);
        this.error.set(err.error?.message || 'Enrollment failed. Please try again.');
        console.error('Error enrolling:', err);
      }
    });
  }

  getFieldError(fieldName: string): string {
    const field = this.enrollForm.get(fieldName);
    if (field?.hasError('required') && field?.touched) {
      return 'This field is required';
    }
    return '';
  }
}