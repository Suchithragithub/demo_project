import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Course } from '../models';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class CourseManagementService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  /**
   * Get all available courses
   * @returns Observable of Course array
   */
  getCourses(): Observable<Course[]> {
    return this.http.get<Course[]>(`${this.apiUrl}/api/course-management/courses`);
  }

  /**
   * Create new course
   * @param course - Course data to create
   * @returns Observable of created Course
   */
  createCourse(course: Course): Observable<Course> {
    return this.http.post<Course>(`${this.apiUrl}/api/course-management/courses`, course);
  }

  /**
   * Delete course
   * @param id - Course ID to delete
   * @returns Observable of void
   */
  deleteCourse(id: number | string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/api/course-management/courses/${id}`);
  }

  /**
   * Get course details for editing
   * @param id - Course ID to retrieve
   * @returns Observable of Course
   */
  getCourseById(id: number | string): Observable<Course> {
    return this.http.get<Course>(`${this.apiUrl}/api/course-management/courses/${id}`);
  }

  /**
   * Update course details
   * @param id - Course ID to update
   * @param course - Updated course data
   * @returns Observable of updated Course
   */
  updateCourse(id: number | string, course: Course): Observable<Course> {
    return this.http.put<Course>(`${this.apiUrl}/api/course-management/courses/${id}`, course);
  }
}
