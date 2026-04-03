import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Admin } from '../models';

export interface AdminLoginRequest {
  username: string;
  password: string;
}

export interface AdminLoginResponse {
  token: string;
  admin: Admin;
}

export interface VerifyPasswordRequest {
  currentPassword: string;
}

export interface VerifyPasswordResponse {
  valid: boolean;
}

export interface UpdatePasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export interface UpdatePasswordResponse {
  success: boolean;
  message: string;
}

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  /**
   * Authenticate admin user with username and password
   * @param credentials Admin login credentials
   * @returns Observable with authentication token and admin data
   */
  login(credentials: AdminLoginRequest): Observable<AdminLoginResponse> {
    return this.http.post<AdminLoginResponse>(
      `${this.apiUrl}/api/admin/auth/login`,
      credentials
    );
  }

  /**
   * Verify admin current password
   * @param request Current password verification request
   * @returns Observable with password validity status
   */
  verifyPassword(request: VerifyPasswordRequest): Observable<VerifyPasswordResponse> {
    const params = new HttpParams().set('currentPassword', request.currentPassword);
    return this.http.get<VerifyPasswordResponse>(
      `${this.apiUrl}/api/admin/password/verify`,
      { params }
    );
  }

  /**
   * Update admin password
   * @param request Password update request with current and new password
   * @returns Observable with update success status
   */
  updatePassword(request: UpdatePasswordRequest): Observable<UpdatePasswordResponse> {
    return this.http.put<UpdatePasswordResponse>(
      `${this.apiUrl}/api/admin/password`,
      request
    );
  }
}
