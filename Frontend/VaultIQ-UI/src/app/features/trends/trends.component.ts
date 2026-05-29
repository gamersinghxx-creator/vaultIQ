import { Component, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-trends',
  standalone: true,
  imports: [CommonModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './trends.component.html'
})
export class TrendsComponent {
  lastUpdated = new Date().toLocaleDateString();
  
  trends = signal([
    { id: 1, topic: 'Micro-SaaS AI Wrappers', source: 'Google Trends', growth: 124, region: 'Global', date: '2 days ago', matched: true, desc: 'AI wrappers targeting highly specific B2B workflows (like legal contract review or invoice parsing) are seeing massive search spikes.', keywords: ['gpt-4', 'b2b', 'automation', 'pdf parsing'], examples: ['ChatPDF', 'SiteGPT', 'Harvey AI'], longevity: 'High (2-3 years until commoditization)' },
    { id: 2, topic: 'Indie Dev Boilerplates', source: 'Reddit /r/SaaS', growth: 86, region: 'US & Europe', date: '5 days ago', matched: false, desc: 'Tools and templates helping solo founders ship faster are dominating developer communities.', keywords: ['boilerplates', 'supabase', 'nextjs', 'stripe'], examples: ['ShipFast', 'SaaS Pegasus'], longevity: 'Medium (1-2 years)' },
    { id: 3, topic: 'Local LLM Privacy Tools', source: 'Twitter X', growth: 210, region: 'Global', date: '12 hours ago', matched: true, desc: 'Enterprises are terrified of sending proprietary data to OpenAI. Tools that wrap local open-source models (Llama 3) for secure chat are trending.', keywords: ['llama3', 'ollama', 'privacy', 'enterprise'], examples: ['PrivateGPT', 'Ollama WebUI'], longevity: 'High (3+ years)' },
    { id: 4, topic: 'AI Sales Agents', source: 'Google Trends', growth: 145, region: 'US', date: '1 week ago', matched: true, desc: 'Replacing SDRs with autonomous AI agents that can browse websites, find leads, and send personalized cold emails.', keywords: ['ai agent', 'outbound', 'apollo'], examples: ['Artisan.co', '11x.ai'], longevity: 'Very High (5+ years)' }
  ]);

  selectedTrend = signal<any>(null);

  constructor(private router: Router) {}

  openModal(trend: any) {
    this.selectedTrend.set(trend);
  }

  closeModal() {
    this.selectedTrend.set(null);
  }

  generateForTrend(trend: any) {
    // Navigates to dashboard where user can trigger generation
    // In full implementation, we'd pass the trend data via state or query params to pre-fill the prompt
    this.router.navigate(['/dashboard']);
  }
}
