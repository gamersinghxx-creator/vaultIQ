import { Injectable, inject, PLATFORM_ID, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { isPlatformBrowser } from '@angular/common';
import { Observable, tap, of, catchError } from 'rxjs';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5119/api/auth';
  private platformId = inject(PLATFORM_ID);
  private router = inject(Router);

  // Task 1: Access token stored in memory only — never persisted to disk.
  // XSS cannot steal a token that doesn't exist in localStorage/sessionStorage.
  private accessToken: string | null = null;

  // Task 3: CSRF token stored in memory, read from login/refresh response body.
  private csrfToken: string | null = null;

  // Angular signal for reactive auth state
  isAuthenticated = signal<boolean>(false);

  constructor(private http: HttpClient) {}

  /**
   * Task 1: Called during APP_INITIALIZER to silently restore auth state on page reload.
   * Uses the HttpOnly refresh cookie (auto-attached by browser) to get a new access token.
   * If the refresh cookie is missing/expired, the user stays logged out — no error shown.
   */
  initAuth(): Observable<boolean> {
    if (!isPlatformBrowser(this.platformId)) {
      // SSR: no cookies available, skip silently
      return of(false);
    }

    // Read CSRF token from cookie for the refresh call
    this.csrfToken = this.readCsrfCookie();

    // If no CSRF cookie exists, user was never logged in (or cookies expired)
    if (!this.csrfToken) {
      this.isAuthenticated.set(false);
      return of(false);
    }

    return this.http.post<any>(`${this.apiUrl}/refresh`, {}, {
      withCredentials: true,
      headers: { 'X-CSRF-Token': this.csrfToken }
    }).pipe(
      tap(res => {
        if (res.accessToken) {
          this.accessToken = res.accessToken;
          this.csrfToken = res.csrfToken || this.csrfToken;
          this.isAuthenticated.set(true);
        }
      }),
      catchError(() => {
        // Refresh failed (401, network error, etc.) — user needs to log in
        this.accessToken = null;
        this.csrfToken = null;
        this.isAuthenticated.set(false);
        return of(false);
      })
    );
  }

  /**
   * Returns the current in-memory access token for the HTTP interceptor.
   */
  getAccessToken(): string | null {
    return this.accessToken;
  }

  login(credentials: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, credentials, { withCredentials: true }).pipe(
      tap(res => {
        if (res.accessToken) {
          // Task 1: Store in memory only — no localStorage
          this.accessToken = res.accessToken;
          // Task 3: Store CSRF token from response
          this.csrfToken = res.csrfToken || null;
          this.isAuthenticated.set(true);
        }
      })
    );
  }

  register(data: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/register`, data, { withCredentials: true });
  }

  logout() {
    const headers: Record<string, string> = {};
    if (this.csrfToken) {
      headers['X-CSRF-Token'] = this.csrfToken;
    }

    return this.http.post(`${this.apiUrl}/logout`, {}, {
      withCredentials: true,
      headers
    }).pipe(
      tap(() => {
        this.clearAuthState();
      }),
      catchError(() => {
        // Even if the server call fails, clear local state
        this.clearAuthState();
        return of(null);
      })
    );
  }

  private clearAuthState() {
    this.accessToken = null;
    this.csrfToken = null;
    this.isAuthenticated.set(false);
    this.router.navigate(['/login']);
  }

  /**
   * Task 3: Read the X-CSRF-Token cookie value.
   * This cookie is set as non-HttpOnly so JavaScript can read it.
   */
  private readCsrfCookie(): string | null {
    if (!isPlatformBrowser(this.platformId)) return null;

    const name = 'X-CSRF-Token=';
    const decodedCookie = decodeURIComponent(document.cookie);
    const cookies = decodedCookie.split(';');
    for (const cookie of cookies) {
      const trimmed = cookie.trim();
      if (trimmed.startsWith(name)) {
        return trimmed.substring(name.length);
      }
    }
    return null;
  }
}
