import { Component, OnInit } from '@angular/core';
import { ILogin } from '../../models/login/ILogin';
import { LoginService } from '../../services/login-service';
import { ActivatedRoute, Route, Router } from '@angular/router';
import { ILoginResponse } from '../../models/login/ILoginResponse';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-login',
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login implements OnInit{
  loginData: ILogin = {
    email: '',
    password: ''
  };
  
  isLoading = false;
  errorMessage = '';
  successMessage = '';
  returnUrl = '/phones';

  constructor(
    private loginService: LoginService,
    private route: ActivatedRoute,
    private router: Router
  ){}

  ngOnInit(): void {
    // Get return URL from query parameters, default to '/products'
    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/phone'

    // If user is already logged in, redirect to return URL
    if(this.loginService.isLoggedIn()){
      this.router.navigate([this.returnUrl]);
    }
  }

  onSubmit(loginForm: any) {
    if (loginForm.valid){
      this.isLoading = true;
      this.errorMessage = '';
      this.successMessage = '';

      this.loginService.login(this.loginData).subscribe({
        next: (response: ILoginResponse) => {
          this.isLoading = false;
          this.successMessage = 'Login successful!';

          // Store the token if provided
          if (response.accessToken){
            this.loginService.setAuthToken(response.accessToken);
          }

          // Navigate to return URL after successful login
          setTimeout(() => {
            this.router.navigate([this.returnUrl]);
          }, 1000)
        },
        error: (error) => {
          this.isLoading = false;
          this.errorMessage = error.error?.message || 'Login failed. Please check your credentials.';
          console.error('Login error: ', error);
        },
      });
    } else {
      this.errorMessage = 'Please fill in the required fields correctly.';
    }
  }

  onReset(loginForm: any){
    loginForm.resetForm();
    this.loginData = {
      email: '',
      password: ''
    };
    this.errorMessage = '';
    this.successMessage = '';
  }
}
