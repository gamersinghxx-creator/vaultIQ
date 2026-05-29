import { Component, inject, OnDestroy, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { OnboardingStateService } from '../../services/onboarding-state.service';
import { ProfileService } from '../../../../core/services/profile.service';
import { IdeaService } from '../../../../core/services/idea.service';

@Component({
  selector: 'app-review-step',
  standalone: true,
  imports: [CommonModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-8 animate-fade-in-up">
      <div class="text-center" *ngIf="!isGenerating && !isComplete">
        <h3 class="text-3xl font-bold text-white mb-2">Review Your Profile</h3>
        <p class="text-slate-400">Everything looks good? Let's generate your ideas.</p>
      </div>

      <!-- Summary Card -->
      <div *ngIf="!isGenerating && !isComplete" class="bg-slate-800/50 p-6 rounded-2xl border border-slate-700 space-y-6">
        <div class="grid grid-cols-2 gap-4">
          <div>
            <p class="text-xs font-semibold text-slate-500 uppercase tracking-wider mb-1">Name</p>
            <p class="font-medium text-white">{{ data.fullName || 'Not provided' }}</p>
          </div>
          <div>
            <p class="text-xs font-semibold text-slate-500 uppercase tracking-wider mb-1">Goal</p>
            <p class="font-medium text-indigo-400">{{ data.primaryGoal || 'Not selected' }}</p>
          </div>
        </div>

        <div>
          <p class="text-xs font-semibold text-slate-500 uppercase tracking-wider mb-2">Top Interests</p>
          <div class="flex flex-wrap gap-2">
            <span *ngFor="let interest of data.interests" class="px-2 py-1 bg-slate-900 border border-slate-700 rounded-md text-xs text-slate-300">
              {{ interest }}
            </span>
            <span *ngIf="!data.interests.length" class="text-sm text-slate-500">None selected</span>
          </div>
        </div>

        <div>
          <p class="text-xs font-semibold text-slate-500 uppercase tracking-wider mb-2">Key Skills</p>
          <div class="flex flex-wrap gap-2">
            <span *ngFor="let skill of data.skills" class="px-2 py-1 bg-indigo-500/10 border border-indigo-500/30 text-indigo-300 rounded-md text-xs">
              {{ skill.name }} ({{ skill.proficiency }})
            </span>
            <span *ngIf="!data.skills.length" class="text-sm text-slate-500">None selected</span>
          </div>
        </div>

        <div class="grid grid-cols-2 gap-4 pt-4 border-t border-slate-700/50">
          <div>
            <p class="text-xs font-semibold text-slate-500 uppercase tracking-wider mb-1">Max Budget</p>
            <p class="font-medium text-emerald-400">₹{{ data.budgetMax | number }}</p>
          </div>
          <div>
            <p class="text-xs font-semibold text-slate-500 uppercase tracking-wider mb-1">Time</p>
            <p class="font-medium text-emerald-400">{{ data.timeCommitment || 'Not selected' }} hrs/wk</p>
          </div>
        </div>
      </div>

      <!-- Action Button -->
      <div class="flex justify-center mt-8" *ngIf="!isGenerating && !isComplete">
        <button 
          (click)="generateIdeas()"
          class="px-8 py-4 bg-gradient-to-r from-indigo-600 to-cyan-600 hover:from-indigo-500 hover:to-cyan-500 text-white rounded-2xl font-bold text-lg shadow-xl shadow-indigo-500/25 transition-all duration-300 hover:-translate-y-1 w-full sm:w-auto flex items-center justify-center gap-3">
          <span>Generate My First Ideas</span>
          <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 10V3L4 14h7v7l9-11h-7z" />
          </svg>
        </button>
      </div>

      <!-- Loading State -->
      <div *ngIf="isGenerating" class="flex flex-col items-center justify-center py-12 space-y-8 animate-fade-in-up">
        <div class="relative w-24 h-24">
          <div class="absolute inset-0 rounded-full border-4 border-slate-800"></div>
          <div class="absolute inset-0 rounded-full border-4 border-t-cyan-400 border-r-indigo-500 border-b-transparent border-l-transparent animate-spin"></div>
        </div>
        <div class="text-center max-w-lg mx-auto">
          <h4 class="text-2xl font-bold text-white mb-4 transition-all duration-300">{{ currentLoadingMessage }}</h4>
          <div class="h-16 flex items-center justify-center">
            <p class="text-slate-400 italic text-lg transition-all duration-500" [ngClass]="{'opacity-0': isFading, 'opacity-100': !isFading}">
              "{{ currentQuote }}"
            </p>
          </div>
        </div>
      </div>

      <!-- Complete State -->
      <div *ngIf="isComplete" class="text-center py-12 space-y-6 animate-fade-in-up">
        <div class="w-20 h-20 bg-emerald-500/20 text-emerald-400 rounded-full flex items-center justify-center mx-auto mb-6 shadow-[0_0_30px_rgba(16,185,129,0.3)]">
          <svg class="w-10 h-10" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="3" d="M5 13l4 4L19 7" />
          </svg>
        </div>
        <h3 class="text-4xl font-bold text-white">Vault Ready!</h3>
        <p class="text-slate-400 text-lg max-w-md mx-auto">We've generated 5 high-potential ideas based on your profile.</p>
        
        <button routerLink="/dashboard" class="mt-8 px-8 py-3 bg-slate-800 hover:bg-slate-700 text-white rounded-xl font-medium transition-colors border border-slate-700">
          Go to Dashboard
        </button>
      </div>
    </div>
  `
})
export class ReviewStepComponent implements OnDestroy {
  state = inject(OnboardingStateService);
  private profileService = inject(ProfileService);
  private ideaService = inject(IdeaService);
  private router = inject(Router);
  
  get data() { return this.state.data(); }

  isGenerating = false;
  isComplete = false;
  isFading = false;
  
  loadingMessages = [
    "Saving your profile...",
    "Analyzing your skills and interests...",
    "Scanning 2,400 market signals...",
    "Scoring opportunities via Claude 3...",
    "Building your vault..."
  ];
  
  quotes = [
    "Ideas are easy. Implementation is hard. – Guy Kawasaki",
    "The best way to predict the future is to create it. – Peter Drucker",
    "Don't worry about failure; you only have to be right once. – Drew Houston",
    "Execution is the multiplier for your ideas. – Derek Sivers",
    "Make something people want. – Paul Graham",
    "Timing, perseverance, and ten years of trying will eventually make you look like an overnight success. – Biz Stone",
    "The only way to win is to learn faster than anyone else. – Eric Ries"
  ];
  
  currentLoadingMessage = this.loadingMessages[0];
  currentQuote = this.quotes[0];
  
  private quoteIntervalId: any;
  private processIntervalId: any;

  generateIdeas() {
    this.isGenerating = true;
    let quoteIndex = 0;
    let processStep = 0;
    
    // Rotate quotes with fade animation every 2.5 seconds
    this.quoteIntervalId = setInterval(() => {
      this.isFading = true;
      setTimeout(() => {
        quoteIndex++;
        this.currentQuote = this.quotes[quoteIndex % this.quotes.length];
        this.isFading = false;
      }, 500);
    }, 2500);
    
    // Progress loading text slowly while HTTP calls happen
    this.processIntervalId = setInterval(() => {
      processStep++;
      if (processStep < this.loadingMessages.length - 1) { // Leave the last message for completion
        this.currentLoadingMessage = this.loadingMessages[processStep];
      }
    }, 3000);

    // 1. Save Profile
    this.profileService.saveProfile({
      fullName: this.data.fullName,
      primaryGoal: this.data.primaryGoal,
      budgetMax: this.data.budgetMax,
      timeCommitment: parseInt(this.data.timeCommitment) || 0,
      interests: this.data.interests,
      skills: this.data.skills
    }).subscribe({
      next: () => {
        // 2. Generate Ideas
        this.ideaService.generateIdeas({}).subscribe({
          next: () => {
            clearInterval(this.processIntervalId);
            clearInterval(this.quoteIntervalId);
            this.currentLoadingMessage = this.loadingMessages[this.loadingMessages.length - 1];
            setTimeout(() => {
              this.isGenerating = false;
              this.isComplete = true;
              // Auto-redirect after 2 seconds
              setTimeout(() => this.router.navigate(['/dashboard']), 2000);
            }, 500);
          },
          error: (err) => {
            console.error('Failed to generate ideas', err);
            // Handle error state gracefully here in production
            clearInterval(this.processIntervalId);
            clearInterval(this.quoteIntervalId);
            this.isGenerating = false;
          }
        });
      },
      error: (err) => {
        console.error('Failed to save profile', err);
        clearInterval(this.processIntervalId);
        clearInterval(this.quoteIntervalId);
        this.isGenerating = false;
      }
    });
  }

  ngOnDestroy() {
    if (this.quoteIntervalId) clearInterval(this.quoteIntervalId);
    if (this.processIntervalId) clearInterval(this.processIntervalId);
  }
}
