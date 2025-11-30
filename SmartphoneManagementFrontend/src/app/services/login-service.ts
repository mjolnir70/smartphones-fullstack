import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ILogin } from '../models/login/ILogin';
import { ILoginResponse } from '../models/login/ILoginResponse';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { jwtDecode } from 'jwt-decode';

@Injectable({
  providedIn: 'root',
})
export class LoginService {
  
  private apiUrl = "http://localhost:5033/auth/login";

  // To emit status of isLoggedIn to subscribers
  private loggedIn = new BehaviorSubject<boolean>(false);
  loggedIn$ = this.loggedIn.asObservable();

  // Dependency injection
  constructor(
    private http: HttpClient
  ){
    const token = this.getAuthToken();
    this.loggedIn.next(!!token);
  }

  login(loginData: ILogin): Observable<ILoginResponse> {
    return this.http.post<ILoginResponse>(this.apiUrl, loginData)
      .pipe(
        tap((res: ILoginResponse) => {
          // save JWT
          this.setAuthToken(res.accessToken);

          // Update reactive state
          this.loggedIn.next(true);
        })
      );
  }

  isLoggedIn(): boolean{
    return !!localStorage.getItem('authToken');
  }

  setAuthToken(token: string): void{
    localStorage.setItem('authToken', token);
  }

  getAuthToken(): string | null{
    return localStorage.getItem('authToken');
  }

  getCurrentUserRole(): string | null {
    const token = this.getAuthToken();
    if (!token) return null;

    try{
      const decoded: any = jwtDecode(token);
      return (
        decoded.role ||
        decoded.roles ||
        decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ||
        null
      );
    } catch (e) {
      console.error('Invalid token format: ', e);
      return null;
    }
  }

  logout(): void{
    // remove JWT
    localStorage.removeItem('authToken');

    // update reactive state
    this.loggedIn.next(false);
  }
}
