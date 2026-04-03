import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormGroup, FormControl, Validators } from '@angular/forms';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { CourseManagementService } from '../../../core/services/course-management.service';
import { Course } from '../../../core/models/course.model';

@Component({
  selector: 'app-edit-course',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './edit-course.component.html',
  styleUrls: ['./edit-course.component.scss']
})
export class EditCourseComponent implements OnInit {
  private courseManagementService = inject(CourseManagementService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  loading = signal(false);
  error = signal<string | null>(null);
  successMessage = signal<string | null>(null);
  courseId: number | null = null;

  courseForm = new FormGroup({
    courseCode: new FormControl('', [Validators.required]),
    courseName: new FormControl('', [Validators.required]),
    courseUnit: new FormControl('', [Validators.required]),
    noofSeats: new FormControl<number | null>(null, [Validators.required, Validators.min(1)])
  });

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id) {
        this.courseId = parseInt(id, 10);
        this.loadCourseDetails();
      } else {
        this.error.set('Course ID is required');
      }
    });
  }

  loadCourseDetails(): void {
    if (!this.courseId) return;

    this.loading.set(true);
    this.error.set(null);

    this.courseManagementService.getCourseById(this.courseId).subscribe({
      next: (course: Course) => {
        this.courseForm.patchValue({
          courseCode: course.courseCode || '',
          courseName: course.courseName || '',
          courseUnit: course.courseUnit || '',
          noofSeats: course.noofSeats || null
        });
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load course details. Please try again.');
        this.loading.set(false);
        console.error('Error loading course:', err);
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

    if (!this.courseId) {
      this.error.set('Course ID is missing');
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    const updatedCourse: Partial<Course> = {
      id: this.courseId,
      courseCode: this.courseForm.value.courseCode || undefined,
      courseName: this.courseForm.value.courseName || undefined,
      courseUnit: this.courseForm.value.courseUnit || undefined,
      noofSeats: this.courseForm.value.noofSeats || undefined
    };

    this.courseManagementService.updateCourse(this.courseId, updatedCourse).subscribe({
      next: () => {
        this.successMessage.set('Course updated successfully!');
        this.loading.set(false);
        setTimeout(() => {
          this.router.navigate(['/admin/courses']);
        }, 1500);
      },
      error: (err: any) => {
        this.error.set('Failed to update course. Please try again.');
        this.loading.set(false);
        console.error('Error updating course:', err);
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/courses']);
  }
}