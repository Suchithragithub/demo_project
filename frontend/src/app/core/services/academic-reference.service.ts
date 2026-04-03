import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Session, Department, Level, Semester } from '../models';

/**
 * Service for managing academic reference data including sessions, departments, levels, and semesters.
 * Provides CRUD operations for all academic reference entities.
 */
@Injectable({
  providedIn: 'root'
})
export class AcademicReferenceService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;
  private readonly baseEndpoint = `${this.apiUrl}/api/academic-reference`;

  // ==================== Session Operations ====================

  /**
   * Get all available sessions
   * @returns Observable of Session array
   */
  getSessions(): Observable<Session[]> {
    return this.http.get<Session[]>(`${this.baseEndpoint}/sessions`);
  }

  /**
   * Create a new session
   * @param session - The session data to create
   * @returns Observable of created Session
   */
  createSession(session: Session): Observable<Session> {
    return this.http.post<Session>(`${this.baseEndpoint}/sessions`, session);
  }

  /**
   * Delete a session by ID
   * @param id - The session ID to delete
   * @returns Observable of void
   */
  deleteSession(id: number | string): Observable<void> {
    return this.http.delete<void>(`${this.baseEndpoint}/sessions/${id}`);
  }

  // ==================== Department Operations ====================

  /**
   * Get all departments
   * @returns Observable of Department array
   */
  getDepartments(): Observable<Department[]> {
    return this.http.get<Department[]>(`${this.baseEndpoint}/departments`);
  }

  /**
   * Create a new department
   * @param department - The department data to create
   * @returns Observable of created Department
   */
  createDepartment(department: Department): Observable<Department> {
    return this.http.post<Department>(`${this.baseEndpoint}/departments`, department);
  }

  /**
   * Delete a department by ID
   * @param id - The department ID to delete
   * @returns Observable of void
   */
  deleteDepartment(id: number | string): Observable<void> {
    return this.http.delete<void>(`${this.baseEndpoint}/departments/${id}`);
  }

  // ==================== Level Operations ====================

  /**
   * Get all academic levels
   * @returns Observable of Level array
   */
  getLevels(): Observable<Level[]> {
    return this.http.get<Level[]>(`${this.baseEndpoint}/levels`);
  }

  /**
   * Create a new academic level
   * @param level - The level data to create
   * @returns Observable of created Level
   */
  createLevel(level: Level): Observable<Level> {
    return this.http.post<Level>(`${this.baseEndpoint}/levels`, level);
  }

  /**
   * Delete an academic level by ID
   * @param id - The level ID to delete
   * @returns Observable of void
   */
  deleteLevel(id: number | string): Observable<void> {
    return this.http.delete<void>(`${this.baseEndpoint}/levels/${id}`);
  }

  // ==================== Semester Operations ====================

  /**
   * Get all semesters
   * @returns Observable of Semester array
   */
  getSemesters(): Observable<Semester[]> {
    return this.http.get<Semester[]>(`${this.baseEndpoint}/semesters`);
  }

  /**
   * Create a new semester
   * @param semester - The semester data to create
   * @returns Observable of created Semester
   */
  createSemester(semester: Semester): Observable<Semester> {
    return this.http.post<Semester>(`${this.baseEndpoint}/semesters`, semester);
  }

  /**
   * Delete a semester by ID
   * @param id - The semester ID to delete
   * @returns Observable of void
   */
  deleteSemester(id: number | string): Observable<void> {
    return this.http.delete<void>(`${this.baseEndpoint}/semesters/${id}`);
  }
}
