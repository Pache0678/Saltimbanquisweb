import { environment } from '../../environments/environment';
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject, tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/auth`;
  
  private currentUserSubject = new BehaviorSubject<string | null>(localStorage.getItem('currentUserEmail'));
  public currentUser$ = this.currentUserSubject.asObservable();

  login(credentials: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, credentials).pipe(
      tap(response => {
        if (response.success && response.user) {
          this.setCurrentUser(response.user.email);
        }
      })
    );
  }

  googleLogin(idToken: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/google`, { idToken }).pipe(
      tap(response => {
        if (response.success && response.user) {
          this.setCurrentUser(response.user.email);
        }
      })
    );
  }

  setCurrentUser(email: string) {
    localStorage.setItem('currentUserEmail', email);
    this.currentUserSubject.next(email);
  }

  getCurrentUserEmail(): string | null {
    return localStorage.getItem('currentUserEmail');
  }

  logout() {
    localStorage.removeItem('currentUserEmail');
    this.currentUserSubject.next(null);
  }

  getUserProfile(email: string): Observable<any> {
    return this.http.get(`${this.apiUrl}/profile/${email}`);
  }

  updateUserProfile(userData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/profile`, userData);
  }

  register(userData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, userData);
  }

  requestPasswordReset(email: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/request-password-reset`, { email });
  }
}
