import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { AcademicReferenceService } from '../../../core/services/academic-reference.service';
import { Session } from '../../../core/models/session.model';

@Component({
  selector: 'app-session',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './session.component.html',
  styleUrls: ['./session.component.scss']
})
export class SessionComponent implements OnInit {
  private fb = inject(FormBuilder);
  private academicReferenceService = inject(AcademicReferenceService);

  sessionForm!: FormGroup;
  sessions = signal<Session[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.initializeForm();
    this.loadSessions();
  }

  private initializeForm(): void {
    this.sessionForm = this.fb.group({
      sesssion: ['', Validators.required]
    });
  }

  private loadSessions(): void {
    this.loading.set(true);
    this.error.set(null);

    this.academicReferenceService.getSessions().subscribe({
      next: (data: Session[]) => {
        this.sessions.set(data);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load sessions. Please try again.');
        this.loading.set(false);
        console.error('Error loading sessions:', err);
      }
    });
  }

  onSubmit(): void {
    if (this.sessionForm.invalid) {
      Object.keys(this.sessionForm.controls).forEach(key => {
        this.sessionForm.get(key)?.markAsTouched();
      });
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    const sessionData: Partial<Session> = {
      sessionName: this.sessionForm.value.sesssion
    };

    this.academicReferenceService.createSession(sessionData).subscribe({
      next: () => {
        this.successMessage.set('Session created successfully!');
        this.sessionForm.reset();
        this.loadSessions();
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to create session. Please try again.');
        this.loading.set(false);
        console.error('Error creating session:', err);
      }
    });
  }

  deleteSession(id: number): void {
    if (!confirm('Are you sure you want to delete this session?')) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    this.academicReferenceService.deleteSession(id).subscribe({
      next: () => {
        this.successMessage.set('Session deleted successfully!');
        this.loadSessions();
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to delete session. Please try again.');
        this.loading.set(false);
        console.error('Error deleting session:', err);
      }
    });
  }
}