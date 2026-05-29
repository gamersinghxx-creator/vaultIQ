import { Component, signal, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-roadmap-list',
  standalone: true,
  imports: [RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './roadmap-list.component.html'
})
export class RoadmapListComponent {
  roadmaps = signal([
    { id: 'rm-1', ideaTitle: 'Micro-SaaS Content Repurposer for Agencies', progress: 35, currentPhase: 'Build MVP', phasesDone: 1, phasesTotal: 4, lastUpdated: '2 hours ago' },
    { id: 'rm-2', ideaTitle: 'AI Legal Contract Reviewer', progress: 0, currentPhase: 'Validation', phasesDone: 0, phasesTotal: 4, lastUpdated: '3 days ago' },
    { id: 'rm-3', ideaTitle: 'Developer Boilerplate for Stripe', progress: 100, currentPhase: 'Grow', phasesDone: 4, phasesTotal: 4, lastUpdated: '1 month ago' }
  ]);
}
