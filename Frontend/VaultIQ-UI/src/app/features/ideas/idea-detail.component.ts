import { Component, OnInit, signal, computed, ChangeDetectionStrategy } from '@angular/core';
import { ActivatedRoute, RouterLink, Router } from '@angular/router';
import { IdeaService } from '../../core/services/idea.service';
import { GeneratedIdea } from '../../core/models/idea.model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-idea-detail',
  standalone: true,
  imports: [RouterLink, CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './idea-detail.component.html'
})
export class IdeaDetailComponent implements OnInit {
  Math = Math;
  idea = signal<GeneratedIdea | null>(null);
  loading = signal(true);
  activeTab = signal('overview');

  // Interactive States
  isSaving = signal(false);
  isSaved = signal(false);
  isGeneratingRoadmap = signal(false);
  
  // Refine States
  refineText = signal('');
  isRefining = signal(false);

  techStack = computed(() => {
    const i = this.idea();
    if (!i || !i.techStackJson) return [];
    try {
      const parsed = JSON.parse(i.techStackJson);
      if (Array.isArray(parsed)) return parsed;
      
      return Object.entries(parsed).map(([key, value]) => ({
        category: key,
        technology: Array.isArray(value) ? value.join(', ') : String(value)
      })).filter(t => t.technology && t.technology !== 'null' && t.technology !== '');
    } catch {
      return [];
    }
  });

  constructor(private route: ActivatedRoute, private ideaService: IdeaService, private router: Router) {}

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.ideaService.getIdea(id).subscribe({
        next: (res) => {
          this.idea.set(res);
          this.loading.set(false);
        },
        error: () => this.loading.set(false)
      });
    }
  }

  saveToVault() {
    const i = this.idea();
    if (!i) return;
    
    this.isSaving.set(true);
    this.ideaService.saveIdea(i.id).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.isSaved.set(true);
      },
      error: () => {
        this.isSaving.set(false);
      }
    });
  }

  generateRoadmap() {
    const i = this.idea();
    if (!i) return;

    this.isGeneratingRoadmap.set(true);
    this.ideaService.generateRoadmap(i.id).subscribe({
      next: (res) => {
        this.isGeneratingRoadmap.set(false);
        // Assuming navigating to roadmap page with the idea ID
        this.router.navigate(['/roadmap', i.id]);
      },
      error: () => {
        this.isGeneratingRoadmap.set(false);
      }
    });
  }

  refineIdea() {
    const i = this.idea();
    const text = this.refineText().trim();
    if (!i || !text) return;

    this.isRefining.set(true);
    this.ideaService.refineIdea(i.id, { feedback: text }).subscribe({
      next: (res) => {
        this.idea.set(res.idea);
        this.refineText.set('');
        this.isRefining.set(false);
      },
      error: () => {
        this.isRefining.set(false);
      }
    });
  }

  getScoreColor(score: number): string {
    if (score >= 7) return 'bg-emerald-500';
    if (score >= 4) return 'bg-amber-500';
    return 'bg-red-500';
  }
  
  getScoreTextColor(score: number): string {
    if (score >= 7) return 'text-emerald-500';
    if (score >= 4) return 'text-amber-500';
    return 'text-red-500';
  }

  getDashOffset(score: number): number {
    const c = 251.2;
    return c - ((score * 10) / 100) * c;
  }
}
