import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AcademicReferenceService } from '../../../core/services/academic-reference.service';
import { Semester } from '../../../core/models/semester.model';

@Component({
  selector: 'app-semester',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './semester.component.html',
  styleUrls: ['./semester.component.scss']
})
export class SemesterComponent implements OnInit {
  private fb = inject(FormBuilder);
  private academicReferenceService = inject(AcademicReferenceService);
  private router = inject(Router);

  semesterForm: FormGroup;
  semesters = signal<Semester[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  constructor() {
    this.semesterForm = this.fb.group({
      semester: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadSemesters();
  }

  loadSemesters(): void {
    this.loading.set(true);
    this.error.set(null);
    
    this.academicReferenceService.getSemesters().subscribe({
      next: (data: any) => {
        this.semesters.set(data);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load semesters. Please try again.');
        this.loading.set(false);
        console.error('Error loading semesters:', err);
      }
    });
  }

  onSubmit(): void {
    if (this.semesterForm.invalid) {
      Object.keys(this.semesterForm.controls).forEach(key => {
        this.semesterForm.get(key)?.markAsTouched();
      });
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    const semesterData = {
      semesterName: this.semesterForm.value.semester
    };

    this.academicReferenceService.createSemester(semesterData).subscribe({
      next: (response: any) => {
        this.successMessage.set('Semester created successfully!');
        this.semesterForm.reset();
        this.loadSemesters();
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to create semester. Please try again.');
        this.loading.set(false);
        console.error('Error creating semester:', err);
      }
    });
  }

  deleteSemester(id: number): void {
    if (!confirm('Are you sure you want to delete this semester?')) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    this.academicReferenceService.deleteSemester(id).subscribe({
      next: () => {
        this.successMessage.set('Semester deleted successfully!');
        this.loadSemesters();
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to delete semester. Please try again.');
        this.loading.set(false);
        console.error('Error deleting semester:', err);
      }
    });
  }
}
