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
    loadComponent: () => import('./features/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'logout',
    canActivate: [authGuard],
    loadComponent: () => import('./features/logout/logout.component').then(m => m.LogoutComponent)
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
    loadComponent: () => import('./features/print/print.component').then(m => m.PrintComponent)
  },
  {
    path: 'admin/login',
    loadComponent: () => import('./features/admin/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'admin/logout',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/logout/logout.component').then(m => m.LogoutComponent)
  },
  {
    path: 'admin/change-password',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/change-password/change-password.component').then(m => m.ChangePasswordComponent)
  },
  {
    path: 'admin/student-registration',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/student-registration/student-registration.component').then(m => m.StudentRegistrationComponent)
  },
  {
    path: 'admin/manage-students',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/manage-students/manage-students.component').then(m => m.ManageStudentsComponent)
  },
  {
    path: 'admin/edit-student-profile',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/edit-student-profile/edit-student-profile.component').then(m => m.EditStudentProfileComponent)
  },
  {
    path: 'admin/course',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/course/course.component').then(m => m.CourseComponent)
  },
  {
    path: 'admin/edit-course',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/edit-course/edit-course.component').then(m => m.EditCourseComponent)
  },
  {
    path: 'admin/session',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/session/session.component').then(m => m.SessionComponent)
  },
  {
    path: 'admin/department',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/department/department.component').then(m => m.DepartmentComponent)
  },
  {
    path: 'admin/level',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/level/level.component').then(m => m.LevelComponent)
  },
  {
    path: 'admin/semester',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/semester/semester.component').then(m => m.SemesterComponent)
  },
  {
    path: 'admin/enroll-history',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/enroll-history/enroll-history.component').then(m => m.EnrollHistoryComponent)
  },
  {
    path: 'admin/print',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/print/print.component').then(m => m.PrintComponent)
  },
  {
    path: 'admin/user-log',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/user-log/user-log.component').then(m => m.UserLogComponent)
  },
  {
    path: '**',
    redirectTo: ''
  }
];