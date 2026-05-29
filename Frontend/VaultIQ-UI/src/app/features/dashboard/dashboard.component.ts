import { Component, OnInit, computed, inject, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ScrollingModule } from '@angular/cdk/scrolling';
import { IdeaService } from '../../core/services/idea.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink, CommonModule, ScrollingModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard.component.html'
})
export class DashboardComponent implements OnInit {
  private ideaService = inject(IdeaService);
  Math = Math;
  ideas = this.ideaService.ideas;
  loading = this.ideaService.loading;
  error = this.ideaService.error;

  totalIdeas = computed(() => this.ideas().length);
  highestScore = computed(() => {
    const sorted = [...this.ideas()].sort((a, b) => b.opportunityScore - a.opportunityScore);
    return sorted.length > 0 ? Math.round(sorted[0].opportunityScore) : 0;
  });
  
  bestMatch = computed(() => {
    const sorted = [...this.ideas()].sort((a, b) => b.opportunityScore - a.opportunityScore);
    return sorted.length > 0 ? sorted[0] : null;
  });

  otherIdeas = computed(() => {
    const match = this.bestMatch();
    return match ? this.ideas().filter(i => i.id !== match.id) : this.ideas();
  });

  constructor() {}

  ngOnInit() {
    this.ideaService.getIdeas().subscribe();
  }

  generateNew() {
    this.ideaService.generateIdeas().subscribe();
  }
}
