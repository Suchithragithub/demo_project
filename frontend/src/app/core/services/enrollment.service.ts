import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CourseEnroll,
  Department,
  Level,
  Semester,
  Session,
  Course,
  Student
} from '../models';

export interface CheckAvailabilityRequest {
  regno: string;
  cid: number;
  sessionid: number;
}

export interface CheckAvailabilityResponse {
  available: boolean;
  alreadyEnrolled: boolean;
  seatsAvailable: boolean;
  message?: string;
}

export interface EnrollmentRequest {
  regno: string;
  cid: number;
  sessionid: number;
  semesterid?: number;
  departmentid?: number;
  levelid?: number;
}

export interface EnrollmentHistoryItem extends CourseEnroll {
  course?: Course;
  session?: Session;
  department?: Department;
  level?: Level;
  semester?: Semester;
  student?: Student;
}

export interface PrintableEnrollmentDetails {
  student?: Student;
  enrollments?: Array<EnrollmentHistoryItem>;
  course?: Course;
  session?: Session;
}

export interface CourseEnrollmentPrintDetails {
  course?: Course;
  session?: Session;
  enrollments?: Array<EnrollmentHistoryItem>;
  students?: Student[];
}

@Injectable({
  providedIn: 'root'
})
export class EnrollmentService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  /**
   * Check if student already enrolled and seat availability
   * @param request Check availability request containing regno, cid, and sessionid
   * @returns Observable of availability check response
   */
  checkAvailability(request: CheckAvailabilityRequest): Observable<CheckAvailabilityResponse> {
    return this.http.post<CheckAvailabilityResponse>(
      `${this.apiUrl}/api/enrollment/check-availability`,
      request
    );
  }

  /**
   * Create new course enrollment record
   * @param enrollment Enrollment data
   * @returns Observable of created enrollment record
   */
  enroll(enrollment: EnrollmentRequest): Observable<CourseEnroll> {
    return this.http.post<CourseEnroll>(
      `${this.apiUrl}/api/enrollment/enroll`,
      enrollment
    );
  }

  /**
   * Get enrollment history with joined course, session, department, level, and semester details
   * @param regno Student registration number
   * @returns Observable of enrollment history items
   */
  getEnrollmentHistory(regno: string): Observable<EnrollmentHistoryItem[]> {
    return this.http.get<EnrollmentHistoryItem[]>(
      `${this.apiUrl}/api/enrollment/history/${encodeURIComponent(regno)}`
    );
  }

  /**
   * Get printable enrollment details with student and course information
   * @param regno Student registration number
   * @returns Observable of printable enrollment details
   */
  getPrintableEnrollment(regno: string): Observable<PrintableEnrollmentDetails> {
    return this.http.get<PrintableEnrollmentDetails>(
      `${this.apiUrl}/api/enrollment/print/${encodeURIComponent(regno)}`
    );
  }

  /**
   * Get all enrollment records with student, course, session, department, level, and semester details
   * @returns Observable of all enrollment history items
   */
  getAllEnrollmentHistory(): Observable<EnrollmentHistoryItem[]> {
    return this.http.get<EnrollmentHistoryItem[]>(
      `${this.apiUrl}/api/enrollment/history`
    );
  }

  /**
   * Get printable enrollment details for a specific course with all enrolled students
   * @param cid Course ID
   * @returns Observable of course enrollment print details
   */
  getPrintableCourseEnrollment(cid: number | string): Observable<CourseEnrollmentPrintDetails> {
    return this.http.get<CourseEnrollmentPrintDetails>(
      `${this.apiUrl}/api/enrollment/print/course/${cid}`
    );
  }
}
