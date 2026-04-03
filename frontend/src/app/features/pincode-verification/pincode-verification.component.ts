import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { StudentManagementService } from '../../core/services/student-management.service';

@Component({
  selector: 'app-pincode-verification',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './pincode-verification.component.html',
  styleUrls: ['./pincode-verification.component.scss']
})
export class PincodeVerificationComponent implements OnInit {
  private fb = inject(FormBuilder);
  private studentManagementService = inject(StudentManagementService);
  private router = inject(Router);

  loading = signal(false);
  error = signal<string | null>(null);
  success = signal<string | null>(null);

  pincodeForm!: FormGroup;
  studentRegno: string = '';

  ngOnInit(): void {
    // Get student regno from session/auth service
    // For now, we'll assume it's stored in sessionStorage
    this.studentRegno = sessionStorage.getItem('studentRegno') || '';
    
    if (!this.studentRegno) {
      this.error.set('Student registration number not found. Please login again.');
      setTimeout(() => {
        this.router.navigate(['/login']);
      }, 2000);
      return;
    }

    this.initializeForm();
  }

  private initializeForm(): void {
    this.pincodeForm = this.fb.group({
      pincode: ['', [Validators.required, Validators.minLength(4)]]
    });
  }

  onSubmit(): void {
    if (this.pincodeForm.invalid) {
      Object.keys(this.pincodeForm.controls).forEach(key => {
        this.pincodeForm.get(key)?.markAsTouched();
      });
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.success.set(null);

    const pincode = this.pincodeForm.get('pincode')?.value;

    this.studentManagementService.verifyPincode(this.studentRegno, pincode).subscribe({
      next: (response: any) => {
        this.loading.set(false);
        this.success.set('PIN verified successfully! Redirecting to enrollment...');
        
        // Store verification status
        sessionStorage.setItem('pincodeVerified', 'true');
        
        setTimeout(() => {
          this.router.navigate(['/enroll']);
        }, 1500);
      },
      error: (err: any) => {
        this.loading.set(false);
        this.error.set(err.error?.message || 'Invalid PIN code. Please try again.');
      }
    });
  }

  getFieldError(fieldName: string): string {
    const field = this.pincodeForm.get(fieldName);
    if (field?.hasError('required') && field?.touched) {
      return 'This field is required';
    }
    if (field?.hasError('minlength') && field?.touched) {
      return 'PIN must be at least 4 characters';
    }
    return '';
  }
}