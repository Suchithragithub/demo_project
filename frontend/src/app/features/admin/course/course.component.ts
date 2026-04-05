import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Course } from '../../../core/models/course.model';
import { CourseManagementService } from '../../../core/services/course-management.service';
import { inject } from '@angular/core';

@Component({
  selector: 'app-course',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './course.component.html',
  styleUrls: ['./course.component.scss']
})
export class CourseComponent implements OnInit {
  private fb = inject(FormBuilder);
  private courseManagementService = inject(CourseManagementService);

  courseForm: FormGroup;
  courses = signal<Course[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  constructor() {
    this.courseForm = this.fb.group({
      coursecode: ['', Validators.required],
      coursename: ['', Validators.required],
      courseunit: ['', Validators.required],
      seatlimit: ['', [Validators.required, Validators.min(1)]]
    });
  }

  ngOnInit(): void {
    this.loadCourses();
  }

  loadCourses(): void {
    this.loading.set(true);
    this.error.set(null);
    
    this.courseManagementService.getCourses().subscribe({
      next: (data: Course[]) => {
        this.courses.set(data);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load courses. Please try again.');
        this.loading.set(false);
        console.error('Error loading courses:', err);
      }
    });
  }

  onSubmit(): void {
    if (this.courseForm.invalid) {
      Object.keys(this.courseForm.controls).forEach(key => {
        this.courseForm.get(key)?.markAsTouched();
      });
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    const courseData: Partial<Course> = {
      courseCode: this.courseForm.value.coursecode,
      courseName: this.courseForm.value.coursename,
      courseUnit: this.courseForm.value.courseunit,
      noofSeats: parseInt(this.courseForm.value.seatlimit, 10)
    };

    this.courseManagementService.createCourse(courseData as Course).subscribe({
      next: (response: any) => {
        this.successMessage.set('Course created successfully!');
        this.courseForm.reset();
        this.loadCourses();
        this.loading.set(false);
        
        setTimeout(() => {
          this.successMessage.set(null);
        }, 3000);
      },
      error: (err: any) => {
        this.error.set('Failed to create course. Please try again.');
        this.loading.set(false);
        console.error('Error creating course:', err);
      }
    });
  }

  deleteCourse(id: number): void {
    if (!confirm('Are you sure you want to delete this course?')) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    this.courseManagementService.deleteCourse(id).subscribe({
      next: () => {
        this.successMessage.set('Course deleted successfully!');
        this.loadCourses();
        this.loading.set(false);
        
        setTimeout(() => {
          this.successMessage.set(null);
        }, 3000);
      },
      error: (err: any) => {
        this.error.set('Failed to delete course. Please try again.');
        this.loading.set(false);
        console.error('Error deleting course:', err);
      }
    });
  }

  getFieldError(fieldName: string): string {
    const field = this.courseForm.get(fieldName);
    if (field?.hasError('required')) {
      return 'This field is required';
    }
    if (field?.hasError('min')) {
      return 'Seat limit must be at least 1';
    }
    return '';
  }
}
