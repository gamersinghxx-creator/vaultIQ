import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { TopbarComponent } from '../topbar/topbar.component';
import { PwaService } from '../../core/services/pwa.service';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [RouterOutlet, SidebarComponent, TopbarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="flex min-h-screen bg-zinc-50 font-sans text-zinc-800">
      <app-sidebar></app-sidebar>
      <div class="flex-1 ml-[220px] flex flex-col relative">
        
        <!-- Offline Banner -->
        @if (pwaService.isOffline()) {
          <div class="w-full bg-amber-500 text-amber-950 px-4 py-2 text-sm font-bold flex items-center justify-center gap-2 z-50">
            <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M18.364 5.636a9 9 0 010 12.728m0 0l-2.829-2.829m2.829 2.829L21 21M15.536 8.464a5 5 0 010 7.072m0 0l-2.829-2.829m-4.243 2.829a4.978 4.978 0 01-1.414-2.83m-1.414 5.658a9 9 0 01-2.167-9.238m7.824 2.167a1 1 0 111.414 1.414m-1.414-1.414L3 3m8.293 8.293l1.414 1.414"></path></svg>
            You're offline — your saved ideas are still available
          </div>
        }

        <!-- PWA Install Prompt -->
        @if (pwaService.showInstallPrompt()) {
          <div class="w-full bg-blue-600 text-white px-4 py-3 text-sm flex items-center justify-between z-50 shadow-md">
            <div class="flex items-center gap-3">
              <div class="w-8 h-8 bg-white rounded-lg flex items-center justify-center shadow-sm">
                <svg class="w-5 h-5 text-blue-600" fill="currentColor" viewBox="0 0 24 24"><path d="M12 2L2 7l10 5 10-5-10-5zM2 17l10 5 10-5M2 12l10 5 10-5"></path></svg>
              </div>
              <div>
                <span class="font-bold block">Install VaultIQ</span>
                <span class="text-blue-100 text-xs">Add to your home screen for offline access</span>
              </div>
            </div>
            <div class="flex items-center gap-2">
              <button (click)="pwaService.showInstallPrompt.set(false)" class="p-2 text-blue-200 hover:text-white transition-colors">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
              </button>
              <button (click)="pwaService.installPwa()" class="px-4 py-1.5 bg-white text-blue-600 font-bold rounded-full shadow-sm hover:bg-blue-50 transition-colors">
                Install
              </button>
            </div>
          </div>
        }

        <app-topbar></app-topbar>
        <main class="flex-1 p-8">
          <router-outlet></router-outlet>
        </main>
      </div>
    </div>
  `
})
export class MainLayoutComponent {
  pwaService = inject(PwaService);
}
