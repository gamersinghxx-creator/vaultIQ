import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OnboardingStateService, Skill } from '../../services/onboarding-state.service';

@Component({
  selector: 'app-skills-step',
  standalone: true,
  imports: [CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-8 animate-fade-in-up">
      <div class="text-center">
        <h3 class="text-3xl font-bold text-white mb-2">What are your skills?</h3>
        <p class="text-slate-400">Add up to 15 skills and your proficiency level.</p>
        <p class="text-sm mt-2" [ngClass]="isValid ? 'text-green-400' : 'text-amber-400'">
          Selected: {{ selectedCount }}/15
        </p>
      </div>

      <!-- Presets -->
      <div class="space-y-3">
        <label class="block text-sm font-medium text-slate-300">Quick Add Presets</label>
        <div class="flex flex-wrap gap-2">
          <button 
            *ngFor="let preset of presets"
            (click)="addSkill(preset, 'Mid')"
            [disabled]="hasSkill(preset) || selectedCount >= 15"
            class="px-3 py-1.5 rounded-lg text-sm transition-all duration-200 border"
            [ngClass]="hasSkill(preset) 
              ? 'bg-indigo-500/20 border-indigo-500 text-indigo-400 opacity-50 cursor-default' 
              : 'bg-slate-900 border-slate-700 text-slate-300 hover:border-slate-500 disabled:opacity-30'">
            + {{ preset }}
          </button>
        </div>
      </div>

      <!-- Custom Add -->
      <div class="flex gap-2 items-end border-t border-slate-700/50 pt-6">
        <div class="flex-1">
          <label class="block text-xs font-medium text-slate-400 mb-1">Skill Name</label>
          <input 
            type="text" 
            [(ngModel)]="customSkill"
            (keyup.enter)="addCustomSkill()"
            [disabled]="selectedCount >= 15"
            class="w-full bg-slate-900 border border-slate-700 rounded-xl px-4 py-2 text-white focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 transition-all outline-none"
            placeholder="e.g. Graphic Design">
        </div>
        <div class="w-1/3">
          <label class="block text-xs font-medium text-slate-400 mb-1">Proficiency</label>
          <select 
            [(ngModel)]="customProficiency"
            [disabled]="selectedCount >= 15"
            class="w-full bg-slate-900 border border-slate-700 rounded-xl px-4 py-2 text-white focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 transition-all outline-none appearance-none">
            <option value="Beginner">Beginner</option>
            <option value="Mid">Mid</option>
            <option value="Expert">Expert</option>
          </select>
        </div>
        <button 
          (click)="addCustomSkill()"
          [disabled]="!customSkill || selectedCount >= 15"
          class="px-4 py-2 bg-indigo-600 hover:bg-indigo-500 text-white rounded-xl font-medium transition-colors disabled:opacity-50">
          Add
        </button>
      </div>

      <!-- Selected Skills List -->
      <div class="space-y-2 mt-6 max-h-60 overflow-y-auto custom-scrollbar pr-2">
        <div *ngFor="let skill of skills; let i = index" 
             class="flex justify-between items-center p-3 bg-slate-800/80 border border-slate-700 rounded-xl animate-fade-in-up"
             style="animation-duration: 0.3s">
          <span class="font-medium text-white">{{ skill.name }}</span>
          
          <div class="flex items-center gap-3">
            <select 
              [ngModel]="skill.proficiency"
              (ngModelChange)="updateProficiency(i, $event)"
              class="bg-slate-900 border border-slate-700 rounded-lg px-2 py-1 text-sm text-slate-300 focus:ring-1 focus:ring-indigo-500 outline-none">
              <option value="Beginner">Beginner</option>
              <option value="Mid">Mid</option>
              <option value="Expert">Expert</option>
            </select>
            <button (click)="removeSkill(i)" class="text-slate-500 hover:text-red-400 transition-colors">
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>
        </div>
        <div *ngIf="skills.length === 0" class="text-center py-6 text-slate-500 italic text-sm">
          No skills added yet. Add at least one to continue.
        </div>
      </div>
    </div>
  `
})
export class SkillsStepComponent {
  state = inject(OnboardingStateService);
  
  presets = ['Angular', 'React', 'Vue', 'ASP.NET', 'Node.js', 'Python', 'SQL', 'Marketing', 'Design', 'Sales'];
  customSkill = '';
  customProficiency: 'Beginner' | 'Mid' | 'Expert' = 'Mid';

  get skills() { return this.state.data().skills; }
  get selectedCount() { return this.skills.length; }
  get isValid() { return this.selectedCount >= 1 && this.selectedCount <= 15; }

  hasSkill(name: string): boolean {
    return this.skills.some(s => s.name.toLowerCase() === name.toLowerCase());
  }

  addSkill(name: string, proficiency: 'Beginner' | 'Mid' | 'Expert') {
    if (!this.hasSkill(name) && this.selectedCount < 15) {
      const updated = [...this.skills, { name, proficiency }];
      this.state.updateData({ skills: updated });
    }
  }

  addCustomSkill() {
    const trimmed = this.customSkill.trim();
    if (trimmed) {
      this.addSkill(trimmed, this.customProficiency);
      this.customSkill = '';
      this.customProficiency = 'Mid';
    }
  }

  updateProficiency(index: number, newLevel: 'Beginner' | 'Mid' | 'Expert') {
    const updated = [...this.skills];
    updated[index].proficiency = newLevel;
    this.state.updateData({ skills: updated });
  }

  removeSkill(index: number) {
    const updated = [...this.skills];
    updated.splice(index, 1);
    this.state.updateData({ skills: updated });
  }
}
