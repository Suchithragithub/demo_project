import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Student, UserLog } from '../models';

/**
 * Service for managing student-related HTTP operations
 * Handles authentication, profile management, and user activity logging
 */
@Injectable({ providedIn: 'root' })
export class StudentManagementService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;
  private readonly baseEndpoint = `${this.apiUrl}/api/student-management`;

  /**
   * Authenticate student with registration number and password
   * @param credentials Object containing regno and password
   * @returns Observable with authentication response
   */
  login(credentials: { regno: string; password: string }): Observable<any> {
    return this.http.post(`${this.baseEndpoint}/auth/login`, credentials);
  }

  /**
   * Log student login activity with IP address and timestamp
   * @param userLog UserLog object containing login details
   * @returns Observable with created log entry
   */
  logUserActivity(userLog: Partial<UserLog>): Observable<UserLog> {
    return this.http.post<UserLog>(`${this.baseEndpoint}/userlog`, userLog);
  }

  /**
   * Update userlog with logout timestamp for current session
   * @param logoutData Object containing session identifier and logout timestamp
   * @returns Observable with updated log entry
   */
  logoutUser(logoutData: Partial<UserLog>): Observable<UserLog> {
    return this.http.put<UserLog>(`${this.baseEndpoint}/userlog/logout`, logoutData);
  }

  /**
   * Verify if the provided password matches the current password
   * @param regno Student registration number
   * @param currentPassword Current password to verify
   * @returns Observable with verification result
   */
  verifyPassword(regno: string, currentPassword: string): Observable<{ isValid: boolean }> {
    const params = new HttpParams().set('password', currentPassword);
    return this.http.get<{ isValid: boolean }>(
      `${this.baseEndpoint}/students/${regno}/password`,
      { params }
    );
  }

  /**
   * Update student password
   * @param regno Student registration number
   * @param passwordData Object containing current and new password
   * @returns Observable with update result
   */
  updatePassword(
    regno: string,
    passwordData: { currentPassword: string; newPassword: string }
  ): Observable<any> {
    return this.http.put(
      `${this.baseEndpoint}/students/${regno}/password`,
      passwordData
    );
  }

  /**
   * Verify student pincode before allowing enrollment
   * @param regno Student registration number
   * @param pincode Pincode to verify
   * @returns Observable with verification result
   */
  verifyPincode(regno: string, pincode: string): Observable<{ isValid: boolean }> {
    return this.http.post<{ isValid: boolean }>(
      `${this.baseEndpoint}/students/${regno}/verify-pincode`,
      { pincode }
    );
  }

  /**
   * Retrieve student profile details by registration number
   * @param regno Student registration number
   * @returns Observable with student profile
   */
  getStudentProfile(regno: string): Observable<Student> {
    return this.http.get<Student>(`${this.baseEndpoint}/students/${regno}`);
  }

  /**
   * Update student profile information (name, photo, CGPA)
   * @param regno Student registration number
   * @param profileData Partial student object with updated fields
   * @returns Observable with updated student profile
   */
  updateStudentProfile(regno: string, profileData: Partial<Student>): Observable<Student> {
    return this.http.put<Student>(
      `${this.baseEndpoint}/students/${regno}/profile`,
      profileData
    );
  }

  /**
   * Check if a student registration number already exists
   * @param regno Registration number to check
   * @returns Observable with availability status
   */
  checkStudentAvailability(regno: string): Observable<{ available: boolean }> {
    return this.http.post<{ available: boolean }>(
      `${this.baseEndpoint}/students/check-availability`,
      { regno }
    );
  }

  /**
   * Register a new student with auto-generated PIN
   * @param student Student object with registration details
   * @returns Observable with created student and generated PIN
   */
  registerStudent(student: Partial<Student>): Observable<Student & { pin?: string }> {
    return this.http.post<Student & { pin?: string }>(
      `${this.baseEndpoint}/students`,
      student
    );
  }

  /**
   * Get all students in the system
   * @returns Observable with array of all students
   */
  getAllStudents(): Observable<Student[]> {
    return this.http.get<Student[]>(`${this.baseEndpoint}/students`);
  }

  /**
   * Delete a student record by registration number
   * @param regno Student registration number
   * @returns Observable with deletion result
   */
  deleteStudent(regno: string): Observable<any> {
    return this.http.delete(`${this.baseEndpoint}/students/${regno}`);
  }

  /**
   * Reset student password to default value
   * @param regno Student registration number
   * @returns Observable with reset result and new default password
   */
  resetStudentPassword(regno: string): Observable<{ password: string }> {
    return this.http.put<{ password: string }>(
      `${this.baseEndpoint}/students/${regno}/reset-password`,
      {}
    );
  }

  /**
   * Get all user login/logout activity logs
   * @returns Observable with array of all user logs
   */
  getAllUserLogs(): Observable<UserLog[]> {
    return this.http.get<UserLog[]>(`${this.baseEndpoint}/userlog`);
  }
}
