import { Component, signal, computed, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-pricing',
  standalone: true,
  imports: [CommonModule, RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './pricing.component.html'
})
export class PricingComponent {
  isAnnual = signal(false);
  showUpgradeModal = signal(false);

  // Pricing calculations
  proMonthly = 999;
  proAnnual = 799; // 20% off
  
  agencyMonthly = 3999;
  agencyAnnual = 3199; // 20% off

  currentProPrice = computed(() => this.isAnnual() ? this.proAnnual : this.proMonthly);
  currentAgencyPrice = computed(() => this.isAnnual() ? this.agencyAnnual : this.agencyMonthly);

  toggleBilling() {
    this.isAnnual.set(!this.isAnnual());
  }

  openUpgradeModal() {
    this.showUpgradeModal.set(true);
  }

  closeUpgradeModal() {
    this.showUpgradeModal.set(false);
  }

  checkout() {
    // In a real app, this would redirect to Stripe Checkout
    console.log('Redirecting to Stripe with plan:', this.isAnnual() ? 'Annual' : 'Monthly');
  }
}
