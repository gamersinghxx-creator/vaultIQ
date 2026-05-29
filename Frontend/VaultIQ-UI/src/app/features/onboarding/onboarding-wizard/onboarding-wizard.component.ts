import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OnboardingStateService } from '../services/onboarding-state.service';
import { WelcomeStepComponent } from '../steps/welcome-step/welcome-step.component';
import { InterestsStepComponent } from '../steps/interests-step/interests-step.component';
import { SkillsStepComponent } from '../steps/skills-step/skills-step.component';
import { BudgetStepComponent } from '../steps/budget-step/budget-step.component';
import { ReviewStepComponent } from '../steps/review-step/review-step.component';

@Component({
  selector: 'app-onboarding-wizard',
  standalone: true,
  imports: [
    CommonModule,
    WelcomeStepComponent,
    InterestsStepComponent,
    SkillsStepComponent,
    BudgetStepComponent,
    ReviewStepComponent
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './onboarding-wizard.component.html',
  styleUrls: ['./onboarding-wizard.component.scss']
})
export class OnboardingWizardComponent {
  stateService = inject(OnboardingStateService);
  
  get currentStep() {
    return this.stateService.currentStep();
  }

  get progressPercentage() {
    return (this.currentStep / 5) * 100;
  }
}
