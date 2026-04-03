import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { StudentManagementService } from '../../core/services/student-management.service';
import { Student } from '../../core/models/student.model';

@Component({
  selector: 'app-my-profile',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './my-profile.component.html',
  styleUrls: ['./my-profile.component.scss']
})
export class MyProfileComponent implements OnInit {
  private fb = inject(FormBuilder);
  private studentService = inject(StudentManagementService);
  private router = inject(Router);

  profileForm!: FormGroup;
  loading = signal(false);
  error = signal<string | null>(null);
  success = signal<string | null>(null);
  student = signal<Student | null>(null);
  selectedFile: File | null = null;
  photoPreview = signal<string | null>(null);
  studentRegno = signal<string>('');

  ngOnInit(): void {
    this.initializeForm();
    this.loadStudentProfile();
  }

  private initializeForm(): void {
    this.profileForm = this.fb.group({
      studentname: ['', [Validators.required]],
      photo: [''],
      cgpa: ['', [Validators.required, Validators.min(0), Validators.max(10)]]
    });
  }

  private loadStudentProfile(): void {
    this.loading.set(true);
    this.error.set(null);

    // Get student regno from session/auth service
    const regno = this.getStudentRegno();
    if (!regno) {
      this.error.set('Student registration number not found. Please login again.');
      this.loading.set(false);
      return;
    }

    this.studentRegno.set(regno);

    this.studentService.getStudent(regno).subscribe({
      next: (data: Student) => {
        this.student.set(data);
        this.profileForm.patchValue({
          studentname: data.studentName || '',
          cgpa: data.cgpa || ''
        });
        if (data.studentPhoto) {
          this.photoPreview.set(data.studentPhoto);
        }
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load profile. Please try again.');
        this.loading.set(false);
        console.error('Error loading profile:', err);
      }
    });
  }

  private getStudentRegno(): string {
    // Get from localStorage or session storage
    const regno = localStorage.getItem('studentRegno') || sessionStorage.getItem('studentRegno');
    return regno || '';
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
      
      // Create preview
      const reader = new FileReader();
      reader.onload = (e: ProgressEvent<FileReader>) => {
        this.photoPreview.set(e.target?.result as string);
      };
      reader.readAsDataURL(this.selectedFile);
    }
  }

  onSubmit(): void {
    if (this.profileForm.invalid) {
      Object.keys(this.profileForm.controls).forEach(key => {
        this.profileForm.get(key)?.markAsTouched();
      });
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.success.set(null);

    const formData = new FormData();
    formData.append('studentname', this.profileForm.get('studentname')?.value);
    formData.append('cgpa', this.profileForm.get('cgpa')?.value);
    
    if (this.selectedFile) {
      formData.append('photo', this.selectedFile);
    }

    const regno = this.studentRegno();

    this.studentService.updateStudentProfile(regno, formData).subscribe({
      next: (response: any) => {
        this.success.set('Profile updated successfully!');
        this.loading.set(false);
        this.selectedFile = null;
        // Reload profile to get updated data
        setTimeout(() => {
          this.loadStudentProfile();
          this.success.set(null);
        }, 2000);
      },
      error: (err: any) => {
        this.error.set('Failed to update profile. Please try again.');
        this.loading.set(false);
        console.error('Error updating profile:', err);
      }
    });
  }

  getFieldError(fieldName: string): string {
    const field = this.profileForm.get(fieldName);
    if (field?.hasError('required')) {
      return `${this.getFieldLabel(fieldName)} is required`;
    }
    if (field?.hasError('min')) {
      return `${this.getFieldLabel(fieldName)} must be at least ${field.errors?.['min'].min}`;
    }
    if (field?.hasError('max')) {
      return `${this.getFieldLabel(fieldName)} must not exceed ${field.errors?.['max'].max}`;
    }
    return '';
  }

  private getFieldLabel(fieldName: string): string {
    const labels: { [key: string]: string } = {
      studentname: 'Student Name',
      cgpa: 'CGPA',
      photo: 'Photo'
    };
    return labels[fieldName] || fieldName;
  }
}