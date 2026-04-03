import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { AcademicReferenceService } from '../../../core/services/academic-reference.service';
import { Level } from '../../../core/models/level.model';

@Component({
  selector: 'app-level',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './level.component.html',
  styleUrls: ['./level.component.scss']
})
export class LevelComponent implements OnInit {
  private fb = inject(FormBuilder);
  private academicReferenceService = inject(AcademicReferenceService);

  levelForm: FormGroup;
  levels = signal<Level[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  constructor() {
    this.levelForm = this.fb.group({
      level: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadLevels();
  }

  loadLevels(): void {
    this.loading.set(true);
    this.error.set(null);
    
    this.academicReferenceService.getLevels().subscribe({
      next: (data: any) => {
        this.levels.set(data);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to load levels. Please try again.');
        this.loading.set(false);
        console.error('Error loading levels:', err);
      }
    });
  }

  onSubmit(): void {
    if (this.levelForm.invalid) {
      Object.keys(this.levelForm.controls).forEach(key => {
        this.levelForm.get(key)?.markAsTouched();
      });
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    const levelData = {
      levelName: this.levelForm.value.level
    };

    this.academicReferenceService.createLevel(levelData).subscribe({
      next: () => {
        this.successMessage.set('Level created successfully!');
        this.levelForm.reset();
        this.loadLevels();
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to create level. Please try again.');
        this.loading.set(false);
        console.error('Error creating level:', err);
      }
    });
  }

  deleteLevel(id: number): void {
    if (!confirm('Are you sure you want to delete this level?')) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.successMessage.set(null);

    this.academicReferenceService.deleteLevel(id).subscribe({
      next: () => {
        this.successMessage.set('Level deleted successfully!');
        this.loadLevels();
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Failed to delete level. Please try again.');
        this.loading.set(false);
        console.error('Error deleting level:', err);
      }
    });
  }
}