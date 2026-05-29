import { Injectable, signal, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { SwUpdate } from '@angular/service-worker';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PwaService {
  isOffline = signal(!navigator.onLine);
  deferredPrompt: any;
  showInstallPrompt = signal(false);

  // Background sync queue
  private apiUrl = 'https://api.vaultiq.com'; // Example URL
  private platformId = inject(PLATFORM_ID);

  constructor(private swUpdate: SwUpdate, private http: HttpClient) {
    if (isPlatformBrowser(this.platformId)) {
      this.initUpdateHandling();
      this.initInstallPrompt();
      this.initOfflineHandling();
    }
  }

  private initUpdateHandling() {
    if (this.swUpdate.isEnabled) {
      this.swUpdate.versionUpdates.subscribe(event => {
        if (event.type === 'VERSION_READY') {
          if (confirm('A new version of VaultIQ is available! Reload?')) {
            window.location.reload();
          }
        }
      });
    }
  }

  private initInstallPrompt() {
    window.addEventListener('beforeinstallprompt', (e: any) => {
      e.preventDefault();
      this.deferredPrompt = e;
      this.showInstallPrompt.set(true);
    });
  }

  async installPwa() {
    if (this.deferredPrompt) {
      this.deferredPrompt.prompt();
      const { outcome } = await this.deferredPrompt.userChoice;
      if (outcome === 'accepted') {
        this.showInstallPrompt.set(false);
      }
      this.deferredPrompt = null;
    }
  }

  private initOfflineHandling() {
    this.isOffline.set(!navigator.onLine);
    window.addEventListener('online', () => {
      this.isOffline.set(false);
      this.processSyncQueue();
    });
    window.addEventListener('offline', () => {
      this.isOffline.set(true);
    });
  }

  queueIdeaForSync(ideaId: string) {
    if (isPlatformBrowser(this.platformId)) {
      const queueStr = localStorage.getItem('vaultiq-sync-queue');
      const queue = queueStr ? JSON.parse(queueStr) : [];
      queue.push(ideaId);
      localStorage.setItem('vaultiq-sync-queue', JSON.stringify(queue));
    }
  }

  private async processSyncQueue() {
    if (isPlatformBrowser(this.platformId)) {
      const queueStr = localStorage.getItem('vaultiq-sync-queue');
      if (!queueStr) return;

      const queue = JSON.parse(queueStr);
      for (const ideaId of queue) {
        try {
          await firstValueFrom(this.http.post(`${this.apiUrl}/${ideaId}/save`, {}));
        } catch (e) {
          console.error('Failed to sync idea', ideaId, e);
        }
      }
      localStorage.removeItem('vaultiq-sync-queue');
    }
  }
}
