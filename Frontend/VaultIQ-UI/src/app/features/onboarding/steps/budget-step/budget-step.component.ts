import { Component, inject, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OnboardingStateService } from '../../services/onboarding-state.service';

@Component({
  selector: 'app-budget-step',
  standalone: true,
  imports: [CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-10 animate-fade-in-up">
      <div class="text-center">
        <h3 class="text-3xl font-bold text-white mb-2">Resources & Commitment</h3>
        <p class="text-slate-400">Let us know what you can invest in your project.</p>
      </div>

      <!-- Budget Slider -->
      <div class="bg-slate-800/80 p-6 rounded-2xl border border-slate-700">
        <label class="block text-sm font-medium text-slate-300 mb-6">Investment Budget (INR)</label>
        
        <div class="text-center mb-8">
          <span class="text-4xl font-bold text-transparent bg-clip-text bg-gradient-to-r from-emerald-400 to-cyan-400">
            ₹{{ displayBudget | number }}
          </span>
          <p class="text-sm text-slate-400 mt-1">Maximum initial budget</p>
        </div>

        <input 
          type="range" 
          min="0" 
          max="6" 
          step="1" 
          [(ngModel)]="sliderValue"
          (ngModelChange)="onSliderChange($event)"
          class="w-full h-2 bg-slate-700 rounded-lg appearance-none cursor-pointer accent-emerald-500">
        
        <div class="flex justify-between text-xs text-slate-500 mt-3 font-medium">
          <span>₹0</span>
          <span>₹10k</span>
          <span>₹50k</span>
          <span>₹2L</span>
          <span>₹5L</span>
        </div>
      </div>

      <!-- Time Commitment -->
      <div>
        <label class="block text-sm font-medium text-slate-300 mb-4">Time Commitment (Hours/Week)</label>
        <div class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-3">
          <label *ngFor="let time of timeOptions" 
                 class="relative flex flex-col items-center justify-center p-4 cursor-pointer rounded-xl border transition-all duration-200"
                 [ngClass]="timeCommitment === time ? 'bg-emerald-500/10 border-emerald-500 text-emerald-400 shadow-[0_0_15px_rgba(16,185,129,0.15)]' : 'bg-slate-900 border-slate-700 text-slate-400 hover:border-slate-500 hover:bg-slate-800'">
            <input 
              type="radio" 
              name="time" 
              [value]="time" 
              [ngModel]="timeCommitment"
              (ngModelChange)="timeCommitment = $event"
              class="sr-only">
            <span class="font-medium text-center">{{ time }}</span>
          </label>
        </div>
      </div>
    </div>
  `
})
export class BudgetStepComponent implements OnInit {
  state = inject(OnboardingStateService);
  
  timeOptions = ['< 5', '5–10', '10–20', '20+', 'Full-time'];
  
  // Snap points for the slider mapping to actual INR values
  budgetSnaps = [0, 10000, 25000, 50000, 100000, 200000, 500000];
  sliderValue = 0;

  get budgetMax() { return this.state.data().budgetMax; }
  set budgetMax(val) { this.state.updateData({ budgetMax: val }); }

  get timeCommitment() { return this.state.data().timeCommitment; }
  set timeCommitment(val) { this.state.updateData({ timeCommitment: val }); }

  get displayBudget() {
    return this.budgetSnaps[this.sliderValue];
  }

  ngOnInit() {
    // Find closest snap point on init
    const current = this.budgetMax;
    let closestIndex = 0;
    let minDiff = Infinity;
    
    this.budgetSnaps.forEach((val, idx) => {
      const diff = Math.abs(val - current);
      if (diff < minDiff) {
        minDiff = diff;
        closestIndex = idx;
      }
    });
    
    this.sliderValue = closestIndex;
  }

  onSliderChange(val: number) {
    this.budgetMax = this.budgetSnaps[val];
  }
}
