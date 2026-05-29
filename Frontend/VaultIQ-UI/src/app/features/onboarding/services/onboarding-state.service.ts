import { Injectable, signal, computed, effect, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';

export interface Skill {
  name: string;
  proficiency: 'Beginner' | 'Mid' | 'Expert';
}

export interface OnboardingState {
  step: number;
  fullName: string;
  country: string;
  primaryGoal: string;
  interests: string[];
  skills: Skill[];
  budgetMin: number;
  budgetMax: number;
  timeCommitment: string;
}

const DEFAULT_STATE: OnboardingState = {
  step: 1,
  fullName: '',
  country: '',
  primaryGoal: '',
  interests: [],
  skills: [],
  budgetMin: 0,
  budgetMax: 500000,
  timeCommitment: ''
};

@Injectable({
  providedIn: 'root'
})
export class OnboardingStateService {
  private platformId = inject(PLATFORM_ID);
  private state = signal<OnboardingState>({ ...DEFAULT_STATE });

  readonly currentStep = computed(() => this.state().step);
  readonly data = computed(() => this.state());

  constructor() {
    this.loadFromStorage();
  }

  private saveToStorage() {
    if (isPlatformBrowser(this.platformId)) {
      localStorage.setItem('vaultiq_onboarding', JSON.stringify(this.state()));
    }
  }

  private loadFromStorage() {
    if (isPlatformBrowser(this.platformId)) {
      const saved = localStorage.getItem('vaultiq_onboarding');
      if (saved) {
        try {
          this.state.set(JSON.parse(saved));
        } catch {
          this.state.set({ ...DEFAULT_STATE });
        }
      }
    }
  }

  updateData(partialData: Partial<OnboardingState>) {
    this.state.update(current => ({ ...current, ...partialData }));
    this.saveToStorage();
  }

  nextStep() {
    this.state.update(current => ({ ...current, step: Math.min(current.step + 1, 5) }));
  }

  prevStep() {
    this.state.update(current => ({ ...current, step: Math.max(current.step - 1, 1) }));
  }

  reset() {
    this.state.set({ ...DEFAULT_STATE });
  }
}
