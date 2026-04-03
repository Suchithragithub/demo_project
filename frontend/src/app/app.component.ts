import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from './core/services/auth.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  title = 'studentregistration';
  authService = inject(AuthService);
  isLoggedIn$: Observable<boolean> = this.authService.isLoggedIn$;
  isAdmin$!: Observable<boolean>;

  logout(): void {
    this.authService.logout();
  }
}