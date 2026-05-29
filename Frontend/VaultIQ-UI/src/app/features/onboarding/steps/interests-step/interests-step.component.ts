import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OnboardingStateService } from '../../services/onboarding-state.service';

@Component({
  selector: 'app-interests-step',
  standalone: true,
  imports: [CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-8 animate-fade-in-up">
      <div class="text-center">
        <h3 class="text-3xl font-bold text-white mb-2">What are your interests?</h3>
        <p class="text-slate-400">Select between 2 and 10 topics you're passionate about.</p>
        <p class="text-sm mt-2" [ngClass]="isValid ? 'text-green-400' : 'text-amber-400'">
          Selected: {{ selectedCount }}/10
        </p>
      </div>

      <div class="space-y-6 max-h-[50vh] overflow-y-auto pr-2 custom-scrollbar">
        <div *ngFor="let category of categories">
          <h4 class="text-sm font-semibold text-slate-500 uppercase tracking-wider mb-3">{{ category.name }}</h4>
          <div class="flex flex-wrap gap-2">
            <button 
              *ngFor="let item of category.items"
              (click)="toggleInterest(item)"
              [disabled]="!isSelected(item) && selectedCount >= 10"
              class="px-4 py-2 rounded-full text-sm font-medium transition-all duration-200 border"
              [ngClass]="isSelected(item) 
                ? 'bg-cyan-500/20 border-cyan-500 text-cyan-400 shadow-[0_0_15px_rgba(6,182,212,0.2)]' 
                : 'bg-slate-900 border-slate-700 text-slate-300 hover:border-slate-500 disabled:opacity-50 disabled:cursor-not-allowed'">
              {{ item }}
            </button>
          </div>
        </div>
      </div>

      <div class="pt-4 border-t border-slate-700/50">
        <label class="block text-sm font-medium text-slate-300 mb-1">Add a custom interest</label>
        <div class="flex gap-2">
          <input 
            type="text" 
            [(ngModel)]="customInterest"
            (keyup.enter)="addCustomInterest()"
            [disabled]="selectedCount >= 10"
            class="flex-1 bg-slate-900 border border-slate-700 rounded-xl px-4 py-2.5 text-white focus:ring-2 focus:ring-cyan-500 focus:border-cyan-500 transition-all outline-none disabled:opacity-50"
            placeholder="e.g. Quantum Computing">
          <button 
            (click)="addCustomInterest()"
            [disabled]="!customInterest || selectedCount >= 10"
            class="px-6 py-2.5 bg-slate-800 hover:bg-slate-700 text-white rounded-xl font-medium transition-colors disabled:opacity-50 border border-slate-700">
            Add
          </button>
        </div>
      </div>
    </div>
  `
})
export class InterestsStepComponent {
  state = inject(OnboardingStateService);
  
  categories = [
    { name: 'Tech', items: ['AI/ML', 'Web Dev', 'Mobile', 'Blockchain', 'Gaming'] },
    { name: 'Lifestyle', items: ['Fitness', 'Travel', 'Food', 'Fashion', 'Mental Health'] },
    { name: 'Culture', items: ['Anime', 'Music', 'Sports', 'Books', 'Art'] },
    { name: 'Business', items: ['Ecommerce', 'Finance', 'Marketing', 'Education', 'HR'] }
  ];

  customInterest = '';

  get interests() { return this.state.data().interests; }
  get selectedCount() { return this.interests.length; }
  get isValid() { return this.selectedCount >= 2 && this.selectedCount <= 10; }

  isSelected(item: string): boolean {
    return this.interests.includes(item);
  }

  toggleInterest(item: string) {
    let current = [...this.interests];
    if (current.includes(item)) {
      current = current.filter(i => i !== item);
    } else {
      if (current.length < 10) {
        current.push(item);
      }
    }
    this.state.updateData({ interests: current });
  }

  addCustomInterest() {
    const trimmed = this.customInterest.trim();
    if (trimmed && !this.isSelected(trimmed) && this.selectedCount < 10) {
      this.toggleInterest(trimmed);
      this.customInterest = '';
    }
  }
}
