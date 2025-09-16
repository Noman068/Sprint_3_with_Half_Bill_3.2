import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { LoginRequest, AuthResponse, SignupRequest, SignupResponse, User } from '../models/auth.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly API_URL = 'http://localhost:5268/api/auth';
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {
    // Check for existing token on service initialization
    const token = sessionStorage.getItem('token');
    const userData = sessionStorage.getItem('userData');
    if (token && userData) {
      const user = JSON.parse(userData);
      this.currentUserSubject.next(user);
    }
  }

  login(loginRequest: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.API_URL}/login`, loginRequest).pipe(
      tap(response => {
        console.log('Login response:', response); // Debug log
        
        const user: User = {
          Firstname: response.Firstname,
          Lastname: response.Lastname,
          Role: response.Role,
          Token: response.Token
        };
        
        console.log('Created user object:', user); // Debug log
        
        sessionStorage.setItem('token', response.Token);
        sessionStorage.setItem('userData', JSON.stringify(user));
        this.currentUserSubject.next(user);
      })
    );
  }

  signup(signupRequest: SignupRequest): Observable<SignupResponse> {
    return this.http.post<SignupResponse>(`${this.API_URL}/signup`, signupRequest);
  }

  logout(): void {
    sessionStorage.removeItem('token');
    sessionStorage.removeItem('userData');
    this.currentUserSubject.next(null);
  }

  getUserRole(): string | null {
    const user = this.currentUserSubject.value;
    return user ? user.Role : null;
  }

  getCurrentUser(): User | null {
    return this.currentUserSubject.value;
  }

  isAuthenticated(): boolean {
    return this.currentUserSubject.value !== null;
  }

  getToken(): string | null {
    return sessionStorage.getItem('token');
  }
}
