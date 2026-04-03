import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormGroup, FormControl, Validators } from '@angular/forms';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { StudentManagementService } from '../../../core/services/student-management.service';
import { Student } from '../../../core/models/student.model';

@Component({
  selector: 'app-edit-student-profile',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './edit-student-profile.component.html',
  styleUrls: ['./edit-student-profile.component.scss']
})
export class EditStudentProfileComponent implements OnInit {
  private studentManagementService = inject(StudentManagementService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  loading = signal(false);
  error = signal<string | null>(null);
  success = signal<string | null>(null);
  student = signal<Student | null>(null);
  selectedFile: File | null = null;
  previewUrl: string | null = null;
  regno: string = '';

  editForm = new FormGroup({
    studentname: new FormControl('', [Validators.required]),
    photo: new FormControl(''),
    cgpa: new FormControl<number | null>(null, [Validators.required, Validators.min(0), Validators.max(10)])
  });

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      this.regno = params['regno'] || '';
      if (this.regno) {
        this.loadStudentDetails();
      } else {
        this.error.set('Student registration number is required');
      }
    });
  }

  loadStudentDetails(): void {
    this.loading.set(true);
    this.error.set(null);

    this.studentManagementService.getStudent(this.regno).subscribe({
      next: (student: Student) => {
        this.student.set(student);
        this.editForm.patchValue({
          studentname: student.studentName || '',
          cgpa: student.cgpa || null
        });
        if (student.studentPhoto) {
          this.previewUrl = student.studentPhoto;
        }
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load student details. Please try again.');
        this.loading.set(false);
        console.error('Error loading student:', err);
      }
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
      
      // Create preview
      const reader = new FileReader();
      reader.onload = (e: ProgressEvent<FileReader>) => {
        this.previewUrl = e.target?.result as string;
      };
      reader.readAsDataURL(this.selectedFile);
    }
  }

  onSubmit(): void {
    if (this.editForm.invalid) {
      Object.keys(this.editForm.controls).forEach(key => {
        this.editForm.get(key)?.markAsTouched();
      });
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.success.set(null);

    const formData = new FormData();
    formData.append('studentname', this.editForm.value.studentname || '');
    formData.append('cgpa', this.editForm.value.cgpa?.toString() || '');
    
    if (this.selectedFile) {
      formData.append('photo', this.selectedFile);
    }

    this.studentManagementService.updateStudentProfile(this.regno, formData).subscribe({
      next: (response: any) => {
        this.loading.set(false);
        this.success.set('Student profile updated successfully!');
        setTimeout(() => {
          this.router.navigate(['/admin/manage-students']);
        }, 2000);
      },
      error: (err: any) => {
        this.loading.set(false);
        this.error.set('Failed to update student profile. Please try again.');
        console.error('Error updating student:', err);
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/admin/manage-students']);
  }
}