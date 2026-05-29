import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OnboardingStateService } from '../../services/onboarding-state.service';

@Component({
  selector: 'app-welcome-step',
  standalone: true,
  imports: [CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-8 animate-fade-in-up">
      <div class="text-center">
        <h3 class="text-3xl font-bold text-white mb-2">Let's build your innovation profile</h3>
        <p class="text-slate-400">Tell us a bit about yourself so we can tailor your VaultIQ experience.</p>
      </div>

      <div class="space-y-4">
        <div>
          <label class="block text-sm font-medium text-slate-300 mb-1">Full Name</label>
          <input 
            type="text" 
            [ngModel]="fullName" 
            (ngModelChange)="fullName = $event"
            class="w-full bg-slate-900 border border-slate-700 rounded-xl px-4 py-3 text-white focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 transition-all outline-none"
            placeholder="Jane Doe">
        </div>

        <div>
          <label class="block text-sm font-medium text-slate-300 mb-1">Country</label>
          <select 
            [ngModel]="country" 
            (ngModelChange)="country = $event"
            class="w-full bg-slate-900 border border-slate-700 rounded-xl px-4 py-3 text-white focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 transition-all outline-none appearance-none">
            <option value="" disabled>Select your country</option>
            <option *ngFor="let c of countries" [value]="c">{{ c }}</option>
          </select>
        </div>
      </div>

      <div>
        <label class="block text-sm font-medium text-slate-300 mb-3">Primary Goal</label>
        <div class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-3">
          <label *ngFor="let goal of goals" 
                 class="relative flex flex-col items-center justify-center p-4 cursor-pointer rounded-xl border transition-all duration-200"
                 [ngClass]="primaryGoal === goal ? 'bg-indigo-500/10 border-indigo-500 text-indigo-400' : 'bg-slate-900 border-slate-700 text-slate-400 hover:border-slate-500 hover:bg-slate-800'">
            <input 
              type="radio" 
              name="goal" 
              [value]="goal" 
              [ngModel]="primaryGoal"
              (ngModelChange)="primaryGoal = $event"
              class="sr-only">
            <span class="font-medium text-center">{{ goal }}</span>
          </label>
        </div>
      </div>
    </div>
  `
})
export class WelcomeStepComponent {
  state = inject(OnboardingStateService);
  
  goals = ['Startup', 'Side Income', 'SaaS', 'Digital Agency', 'Student Project'];
  countries = ['United States', 'United Kingdom', 'India', 'Canada', 'Australia', 'Germany', 'France', 'Other'];

  get fullName() { return this.state.data().fullName; }
  set fullName(val) { this.state.updateData({ fullName: val }); }

  get country() { return this.state.data().country; }
  set country(val) { this.state.updateData({ country: val }); }

  get primaryGoal() { return this.state.data().primaryGoal; }
  set primaryGoal(val) { this.state.updateData({ primaryGoal: val }); }
}
