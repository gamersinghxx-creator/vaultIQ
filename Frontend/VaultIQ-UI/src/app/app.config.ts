import { ApplicationConfig, provideZoneChangeDetection, isDevMode, APP_INITIALIZER, inject } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { routes } from './app.routes';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { cacheInterceptor } from './core/interceptors/cache.interceptor';
import { provideServiceWorker } from '@angular/service-worker';
import { provideClientHydration } from '@angular/platform-browser';
import { AuthService } from './core/services/auth.service';
import { lastValueFrom } from 'rxjs';

/**
 * Task 1: APP_INITIALIZER that silently refreshes the access token on page load/reload.
 * Uses the HttpOnly refresh cookie to re-mint an access token without forcing re-login.
 * If the refresh fails (no cookie, expired, etc.), the user stays logged out — no error.
 */
function initializeAuth(): () => Promise<any> {
  const authService = inject(AuthService);
  return () => lastValueFrom(authService.initAuth());
}

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }), 
    provideRouter(routes),
    provideHttpClient(withInterceptors([authInterceptor, cacheInterceptor])),
    {
      provide: APP_INITIALIZER,
      useFactory: initializeAuth,
      multi: true
    },
    provideServiceWorker('ngsw-worker.js', {
      enabled: !isDevMode(),
      registrationStrategy: 'registerWhenStable:30000'
    }),
    provideClientHydration()
  ]
};
