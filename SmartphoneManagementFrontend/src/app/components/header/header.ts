import { Component } from '@angular/core';
import { LoginService } from '../../services/login-service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-header',
  imports: [CommonModule],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header {
  menuOpen = false;
  role: string | null = '';
  isAdmin: boolean = false;
  isLoggedIn: boolean = false;

constructor(private loginService: LoginService,
  private router: Router
) {}

  ngOnInit() {
    // subscribe to login-service's behaviour subject so header updates reactively
    this.loginService.loggedIn$.subscribe(isLogged => {
      this.isLoggedIn = isLogged;

      if (isLogged) {
        this.role = this.loginService.getCurrentUserRole();
        this.isAdmin = this.role === 'Admin';
      } else {
        this.role = null;
        this.isAdmin = false;
      }
    });
  }

  toggleMenu() {
    this.menuOpen = !this.menuOpen;
  }

  navigateAndClose(route: string) {
    // 1. Navigate immediately
    this.router.navigate([route]); 

    // 2. Close the menu after a brief delay (e.g., 300ms)
    // ensures the router has time to act before the DOM/menu state changes.
    setTimeout(() => {
      this.menuOpen = false;
     }, 300);
  }

  logout() {
    this.loginService.logout();
    this.menuOpen = false;
    this.router.navigate(['/login']);
  }
}
