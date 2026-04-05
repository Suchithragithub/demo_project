import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CourseEnroll, Department, Level, Semester, Session, Course, Student } from '../models';

export interface EnrollmentHistoryItem extends CourseEnroll {
  course?: Course;
  session?: Session;
  department?: Department;
  level?: Level;
  semester?: Semester;
  student?: Student;
}

export interface PrintableEnrollmentDetails {
  student: Student;
  enrollments?: Array<EnrollmentHistoryItem>;
  course?: Course;
  session?: Session;
}

@Injectable({ providedIn: 'root' })
export class EnrollmentService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  checkAvailability(courseId: number, studentRegno: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/api/enrollment/check-availability/enrollment?courseId=${courseId}&studentRegno=${studentRegno}`);
  }

  enroll(enrollment: any): Observable<CourseEnroll> {
    return this.http.post<CourseEnroll>(`${this.apiUrl}/api/enrollment/enroll`, enrollment);
  }

  getEnrollmentHistory(regno: string): Observable<EnrollmentHistoryItem[]> {
    return this.http.get<EnrollmentHistoryItem[]>(`${this.apiUrl}/api/enrollment/history/${encodeURIComponent(regno)}`);
  }

  getAllEnrollmentHistory(): Observable<EnrollmentHistoryItem[]> {
    return this.http.get<EnrollmentHistoryItem[]>(`${this.apiUrl}/api/enrollment/admin/enroll-history`);
  }

  getPrintableEnrollment(regno: string): Observable<PrintableEnrollmentDetails> {
    return this.http.get<PrintableEnrollmentDetails>(`${this.apiUrl}/api/enrollment/print/${encodeURIComponent(regno)}`);
  }

  getPrintableCourseEnrollment(cid: number | string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/api/enrollment/print/course/${cid}`);
  }
}