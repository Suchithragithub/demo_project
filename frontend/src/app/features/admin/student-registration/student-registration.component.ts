import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { StudentManagementService } from '../../../core/services/student-management.service';
import { Student } from '../../../core/models/student.model';

@Component({
  selector: 'app-student-registration',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './student-registration.component.html',
  styleUrls: ['./student-registration.component.scss']
})
export class StudentRegistrationComponent implements OnInit {
  private fb = inject(FormBuilder);
  private studentService = inject(StudentManagementService);
  private router = inject(Router);

  registrationForm!: FormGroup;
  loading = signal(false);
  error = signal<string | null>(null);
  success = signal<string | null>(null);
  regnoChecking = signal(false);
  regnoAvailable = signal<boolean | null>(null);
  generatedPin = signal<string | null>(null);

  ngOnInit(): void {
    this.initializeForm();
  }

  private initializeForm(): void {
    this.registrationForm = this.fb.group({
      studentname: ['', [Validators.required]],
      studentregno: ['', [Validators.required]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  checkRegnoAvailability(): void {
    const regno = this.registrationForm.get('studentregno')?.value;
    
    if (!regno || regno.trim() === '') {
      this.regnoAvailable.set(null);
      return;
    }

    this.regnoChecking.set(true);
    this.error.set(null);

    this.studentService.checkAvailability(regno).subscribe({
      next: (response: any) => {
        this.regnoChecking.set(false);
        if (response && response.available === false) {
          this.regnoAvailable.set(false);
          this.error.set('Registration number already exists');
        } else {
          this.regnoAvailable.set(true);
          this.error.set(null);
        }
      },
      error: (err: any) => {
        this.regnoChecking.set(false);
        this.regnoAvailable.set(true);
        this.error.set(null);
      }
    });
  }

  onSubmit(): void {
    if (this.registrationForm.invalid) {
      Object.keys(this.registrationForm.controls).forEach(key => {
        this.registrationForm.get(key)?.markAsTouched();
      });
      return;
    }

    if (this.regnoAvailable() === false) {
      this.error.set('Please use a different registration number');
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.success.set(null);

    const formData: Partial<Student> = {
      studentRegno: this.registrationForm.get('studentregno')?.value,
      studentName: this.registrationForm.get('studentname')?.value,
      password: this.registrationForm.get('password')?.value
    };

    this.studentService.registerStudent(formData).subscribe({
      next: (response: any) => {
        this.loading.set(false);
        if (response && response.pin) {
          this.generatedPin.set(response.pin);
        }
        this.success.set('Student registered successfully! PIN has been auto-generated.');
        this.registrationForm.reset();
        this.regnoAvailable.set(null);
        
        setTimeout(() => {
          this.router.navigate(['/admin/manage-students']);
        }, 3000);
      },
      error: (err: any) => {
        this.loading.set(false);
        this.error.set(err.error?.message || 'Failed to register student. Please try again.');
      }
    });
  }

  resetForm(): void {
    this.registrationForm.reset();
    this.error.set(null);
    this.success.set(null);
    this.regnoAvailable.set(null);
    this.generatedPin.set(null);
  }
}