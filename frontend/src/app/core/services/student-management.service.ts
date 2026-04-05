import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Student } from '../models/student.model';
import { UserLog } from '../models/user-log.model';

@Injectable({ providedIn: 'root' })
export class StudentManagementService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;
  private readonly baseEndpoint = `${this.apiUrl}/api/student-management`;

  login(credentials: { regno: string; password: string }): Observable<any> {
    return this.http.post(`${this.baseEndpoint}/auth/login`, credentials);
  }

  logUserActivity(userLog: Partial<UserLog>): Observable<UserLog> {
    return this.http.post<UserLog>(`${this.baseEndpoint}/userlog`, userLog);
  }

  logoutUser(logoutData: Partial<UserLog>): Observable<UserLog> {
    return this.http.put<UserLog>(`${this.baseEndpoint}/userlog/logout`, logoutData);
  }

  verifyPassword(regno: string, currentPassword: string): Observable<{ isValid: boolean }> {
    const params = new HttpParams().set('password', currentPassword);
    return this.http.get<{ isValid: boolean }>(`${this.baseEndpoint}/students/${regno}/password`, { params });
  }

  updatePassword(regno: string, passwordData: { currentPassword: string; newPassword: string }): Observable<any> {
    return this.http.put(`${this.baseEndpoint}/students/${regno}/password`, passwordData);
  }

  verifyPincode(regno: string, pincode: string): Observable<{ isValid: boolean }> {
    return this.http.post<{ isValid: boolean }>(`${this.baseEndpoint}/students/${regno}/verify-pincode`, { pincode });
  }

  getStudent(regno: string): Observable<Student> {
    return this.http.get<Student>(`${this.baseEndpoint}/students/${regno}`);
  }

  updateStudentProfile(regno: string, profileData: Partial<Student> | FormData): Observable<Student> {
    return this.http.put<Student>(`${this.baseEndpoint}/students/${regno}/profile`, profileData);
  }

  checkAvailability(regno: string): Observable<{ available: boolean }> {
    return this.http.post<{ available: boolean }>(`${this.baseEndpoint}/students/check-availability`, { regno });
  }

  registerStudent(student: Partial<Student>): Observable<Student & { pin?: string }> {
    return this.http.post<Student & { pin?: string }>(`${this.baseEndpoint}/students`, student);
  }

  getStudents(): Observable<Student[]> {
    return this.http.get<Student[]>(`${this.baseEndpoint}/students`);
  }

  deleteStudent(regno: string): Observable<any> {
    return this.http.delete(`${this.baseEndpoint}/students/${regno}`);
  }

  resetStudentPassword(regno: string): Observable<{ password: string }> {
    return this.http.put<{ password: string }>(`${this.baseEndpoint}/students/${regno}/reset-password`, {});
  }

  getAllUserLogs(): Observable<UserLog[]> {
    return this.http.get<UserLog[]>(`${this.baseEndpoint}/userlog`);
  }
}