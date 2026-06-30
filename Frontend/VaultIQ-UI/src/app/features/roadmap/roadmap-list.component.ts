import { Component, OnInit, signal, ChangeDetectionStrategy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { IdeaService } from '../../core/services/idea.service';

@Component({
  selector: 'app-roadmap-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './roadmap-list.component.html'
})
export class RoadmapListComponent implements OnInit {
  private ideaService = inject(IdeaService);

  roadmaps = signal<any[]>([]);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);

  ngOnInit() {
    this.loadRoadmaps();
  }

  loadRoadmaps() {
    this.loading.set(true);
    this.error.set(null);

    this.ideaService.getUserRoadmaps().subscribe({
      next: (res) => {
        this.roadmaps.set(res);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Failed to load roadmaps. Please try again.');
        this.loading.set(false);
      }
    });
  }

  formatLastUpdated(dateStr: string): string {
    if (!dateStr) return 'Recently';
    const date = new Date(dateStr);
    const now = new Date();
    const diffMs = now.getTime() - date.getTime();
    const diffMins = Math.floor(diffMs / 60000);
    const diffHours = Math.floor(diffMins / 60);
    const diffDays = Math.floor(diffHours / 24);

    if (diffMins < 60) return `${diffMins} minutes ago`;
    if (diffHours < 24) return `${diffHours} hours ago`;
    return `${diffDays} days ago`;
  }
}
