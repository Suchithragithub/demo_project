import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { adminGuard } from './core/guards/admin.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },
  {
    path: 'login',
    loadComponent: () => import('./features/student-login/student-login.component').then(m => m.StudentLoginComponent)
  },
  {
    path: 'logout',
    canActivate: [authGuard],
    loadComponent: () => import('./features/student-logout/student-logout.component').then(m => m.StudentLogoutComponent)
  },
  {
    path: 'change-password',
    canActivate: [authGuard],
    loadComponent: () => import('./features/change-password/change-password.component').then(m => m.ChangePasswordComponent)
  },
  {
    path: 'pincode-verification',
    canActivate: [authGuard],
    loadComponent: () => import('./features/pincode-verification/pincode-verification.component').then(m => m.PincodeVerificationComponent)
  },
  {
    path: 'my-profile',
    canActivate: [authGuard],
    loadComponent: () => import('./features/my-profile/my-profile.component').then(m => m.MyProfileComponent)
  },
  {
    path: 'enroll',
    canActivate: [authGuard],
    loadComponent: () => import('./features/enroll/enroll.component').then(m => m.EnrollComponent)
  },
  {
    path: 'enroll-history',
    canActivate: [authGuard],
    loadComponent: () => import('./features/enroll-history/enroll-history.component').then(m => m.EnrollHistoryComponent)
  },
  {
    path: 'print',
    canActivate: [authGuard],
    loadComponent: () => import('./features/print-enrollment/print-enrollment.component').then(m => m.PrintEnrollmentComponent)
  },
  {
    path: 'admin/login',
    loadComponent: () => import('./features/admin-login/admin-login.component').then(m => m.AdminLoginComponent)
  },
  {
    path: 'admin/logout',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin-logout/admin-logout.component').then(m => m.AdminLogoutComponent)
  },
  {
    path: 'admin/change-password',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin-change-password/admin-change-password.component').then(m => m.AdminChangePasswordComponent)
  },
  {
    path: 'admin/student-registration',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/student-registration/student-registration.component').then(m => m.StudentRegistrationComponent)
  },
  {
    path: 'admin/manage-students',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/manage-students/manage-students.component').then(m => m.ManageStudentsComponent)
  },
  {
    path: 'admin/edit-student-profile',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/edit-student-profile/edit-student-profile.component').then(m => m.EditStudentProfileComponent)
  },
  {
    path: 'admin/course',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/course-management/course-management.component').then(m => m.CourseManagementComponent)
  },
  {
    path: 'admin/edit-course',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/edit-course/edit-course.component').then(m => m.EditCourseComponent)
  },
  {
    path: 'admin/session',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/session-management/session-management.component').then(m => m.SessionManagementComponent)
  },
  {
    path: 'admin/department',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/department-management/department-management.component').then(m => m.DepartmentManagementComponent)
  },
  {
    path: 'admin/level',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/level-management/level-management.component').then(m => m.LevelManagementComponent)
  },
  {
    path: 'admin/semester',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/semester-management/semester-management.component').then(m => m.SemesterManagementComponent)
  },
  {
    path: 'admin/enroll-history',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin-enroll-history/admin-enroll-history.component').then(m => m.AdminEnrollHistoryComponent)
  },
  {
    path: 'admin/print',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin-print-enrollment/admin-print-enrollment.component').then(m => m.AdminPrintEnrollmentComponent)
  },
  {
    path: 'admin/user-log',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/user-log/user-log.component').then(m => m.UserLogComponent)
  },
  {
    path: '**',
    redirectTo: ''
  }
];