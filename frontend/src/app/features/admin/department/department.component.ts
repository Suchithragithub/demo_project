import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { AcademicReferenceService } from '../../../core/services/academic-reference.service';
import { Department } from '../../../core/models/department.model';
import { inject } from '@angular/core';

@Component({
  selector: 'app-department',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './department.component.html',
  styleUrls: ['./department.component.scss']
})
export class DepartmentComponent implements OnInit {
  private fb = inject(FormBuilder);
  private academicReferenceService = inject(AcademicReferenceService);

  departmentForm: FormGroup;
  departments = signal<Department[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  constructor() {
    this.departmentForm = this.fb.group({
      department: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadDepartments();
  }

  loadDepartments(): void {
    this.loading.set(true);
    this.error.set(null);
    
    this.academicReferenceService.getDepartments().subscribe({
      next: (data: any) => {
        this.departments.set(data);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load departments. Please try again.');
        this.loading.set(false);
        console.error('Error loading departments:', err);
      }
    });
  }

  onSubmit(): void {
    if (this.departmentForm.invalid) {
      Object.keys(this.departmentForm.controls).forEach(key => {
        this.departmentForm.get(key)?.markAsTouched();
      });
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    const departmentData: Partial<Department> = {
      departmentName: this.departmentForm.value.department
    };

    this.academicReferenceService.createDepartment(departmentData as Department).subscribe({
      next: (response: any) => {
        this.successMessage.set('Department created successfully!');
        this.departmentForm.reset();
        this.loadDepartments();
        this.loading.set(false);
        
        setTimeout(() => {
          this.successMessage.set(null);
        }, 3000);
      },
      error: (err: any) => {
        this.error.set('Failed to create department. Please try again.');
        this.loading.set(false);
        console.error('Error creating department:', err);
      }
    });
  }

  deleteDepartment(id: number): void {
    if (!confirm('Are you sure you want to delete this department?')) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    this.academicReferenceService.deleteDepartment(id).subscribe({
      next: () => {
        this.successMessage.set('Department deleted successfully!');
        this.loadDepartments();
        this.loading.set(false);
        
        setTimeout(() => {
          this.successMessage.set(null);
        }, 3000);
      },
      error: (err: any) => {
        this.error.set('Failed to delete department. Please try again.');
        this.loading.set(false);
        console.error('Error deleting department:', err);
      }
    });
  }
}