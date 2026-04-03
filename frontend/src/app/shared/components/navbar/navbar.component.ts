import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive, Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss'
})
export class NavbarComponent implements OnInit {
  isLoggedIn$!: Observable<boolean>;
  isCollapsed = true;

  navLinks = [
    { name: 'Login', route: '/login', requiresAuth: false },
    { name: 'Change Password', route: '/change-password', requiresAuth: true },
    { name: 'Pincode Verification', route: '/pincode-verification', requiresAuth: true },
    { name: 'My Profile', route: '/my-profile', requiresAuth: true },
    { name: 'Enroll', route: '/enroll', requiresAuth: true },
    { name: 'Enroll History', route: '/enroll-history', requiresAuth: true },
    { name: 'Print Enrollment', route: '/print', requiresAuth: true }
  ];

  constructor(
    public authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.isLoggedIn$ = this.authService.isLoggedIn$;
  }

  isLoggedIn(): boolean {
    return this.authService.isLoggedIn();
  }

  shouldShowLink(link: any): boolean {
    if (link.requiresAuth) {
      return this.isLoggedIn();
    }
    return !this.isLoggedIn();
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  toggleNavbar(): void {
    this.isCollapsed = !this.isCollapsed;
  }
}