import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, tap, catchError, throwError } from 'rxjs';
import { LoginResponse, UserInfoResponse } from '../interfaces/iuser';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'https://localhost:7134/api/auth';

  
  login(email: string, password: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(
      `${this.apiUrl}/login`,
      { email, password },
      { 
        withCredentials: true, 
        headers: new HttpHeaders({
          'Content-Type': 'application/json'
        })
      }
    ).pipe(
      tap((response: LoginResponse) => {
        if (response.success && response.userName) {          
          localStorage.setItem('userName', response.userName);
          localStorage.setItem('userEmail', response.email || '');
          localStorage.setItem('isLoggedIn', 'true');
        }
      }),
      catchError(error => {
        let message = 'Error desconocido';
        
        if (error.status === 401) {
          message = error.error?.message || 'Email o contraseña incorrectos';
        } else if (error.status === 423) {
          message = 'Cuenta bloqueada. Intente más tarde.';
        } else if (error.status === 403) {
          message = error.error?.message || 'Acceso denegado';
        } else if (error.status === 400) {
          message = error.error?.message || 'Datos inválidos';
        }
        
        return throwError(() => ({ status: error.status, message }));
      })
    );
  }
 
  logout(): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/logout`,
      {},
      { withCredentials: true }
    ).pipe(
      tap(() => {      
        localStorage.removeItem('userName');
        localStorage.removeItem('userEmail');
        localStorage.removeItem('isLoggedIn');
      }),
      catchError(error => {       
        localStorage.removeItem('userName');
        localStorage.removeItem('userEmail');
        localStorage.removeItem('isLoggedIn');
        return throwError(() => error);
      })
    );
  }
 
  validateSession(): Observable<UserInfoResponse> {
    return this.http.get<UserInfoResponse>(
      `${this.apiUrl}/me`,
      { withCredentials: true }
    ).pipe(
      catchError(() => {       
        localStorage.removeItem('userName');
        localStorage.removeItem('userEmail');
        localStorage.removeItem('isLoggedIn');
        return throwError(() => ({ status: 401, message: 'Sesión expirada' }));
      })
    );
  }

  getCurrentUser(): { userName: string; email: string } | null {
    const userName = localStorage.getItem('userName');
    const email = localStorage.getItem('userEmail');
    
    if (userName && email) {
      return { userName, email };
    }
    return null;
  }
  
  isLoggedIn(): boolean {
    return localStorage.getItem('isLoggedIn') === 'true';
  }
}