export interface Student {
  id?: number;
  studentRegno: string;
  name: string;
  email?: string;
  password?: string;
  photo?: string;
  cgpa?: number;
  pincode?: string;
  departmentid?: number;
  levelid?: number;
  semesterid?: number;
  department?: Department;
  level?: Level;
  semester?: Semester;
}

export interface Admin {
  id?: number;
  username: string;
  password?: string;
  email?: string;
  name?: string;
}

export interface Session {
  id?: number;
  sessionName: string;
  startDate?: Date;
  endDate?: Date;
}

export interface Department {
  id?: number;
  departmentName: string;
  code?: string;
}

export interface Level {
  id?: number;
  levelName: string;
  code?: string;
}

export interface Semester {
  id?: number;
  semesterName: string;
  code?: string;
}

export interface Course {
  id?: number;
  courseCode: string;
  courseName: string;
  unit?: number;
  departmentid?: number;
  levelid?: number;
  semesterid?: number;
  sessionid?: number;
  maxCapacity?: number;
  currentEnrollment?: number;
  department?: Department;
  level?: Level;
  semester?: Semester;
  session?: Session;
}

export interface CourseEnroll {
  id?: number;
  regno: string;
  cid: number;
  sessionid: number;
  enrollmentDate?: Date;
  departmentid?: number;
  levelid?: number;
  semesterid?: number;
}

export interface UserLog {
  id?: number;
  regno: string;
  loginTime?: Date;
  logoutTime?: Date;
  ipAddress?: string;
  sessionId?: string;
}