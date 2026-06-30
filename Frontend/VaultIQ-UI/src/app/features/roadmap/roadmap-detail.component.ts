import { Component, OnInit, signal, ChangeDetectionStrategy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { IdeaService } from '../../core/services/idea.service';

interface ChatMessage {
  role: 'assistant' | 'user';
  content: string;
}

@Component({
  selector: 'app-roadmap-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './roadmap-detail.component.html'
})
export class RoadmapDetailComponent implements OnInit {
  private ideaService = inject(IdeaService);
  private route = inject(ActivatedRoute);

  ideaId = this.route.snapshot.paramMap.get('id') || '';

  // Core signals
  phases = signal<any[]>([]);
  ideaTitle = signal<string>('');
  ideaDescription = signal<string>('');
  revenueModel = signal<string>('');
  parsedTechStack = signal<any>({
    frontend: 'Angular',
    backend: '.NET Core',
    database: 'SQLite',
    ai: 'Groq API',
    hosting: 'Localhost'
  });

  // UI state signals
  loading = signal<boolean>(true);
  generating = signal<boolean>(false);
  error = signal<string | null>(null);
  showClaudeModal = signal(false);
  
  // Chat signals
  chatMessages = signal<ChatMessage[]>([]);
  chatInput = signal('');
  isChatLoading = signal(false);

  ngOnInit() {
    if (this.ideaId) {
      this.loadRoadmap();
    } else {
      this.error.set('No Idea ID specified in the route.');
      this.loading.set(false);
    }
  }

  loadRoadmap() {
    this.loading.set(true);
    this.error.set(null);

    this.ideaService.getRoadmap(this.ideaId).subscribe({
      next: (res) => {
        this.ideaTitle.set(res.ideaTitle);
        this.ideaDescription.set(res.ideaDescription);
        this.revenueModel.set(res.revenueModel || 'Not Specified');
        this.parseTechStack(res.techStackJson);
        this.phases.set(this.preparePhases(res.phases));
        
        this.loading.set(false);
        this.loadChatHistory();
      },
      error: (err) => {
        if (err.status === 404) {
          // No roadmap exists yet -> trigger auto-generation
          this.generateRoadmap(false);
        } else {
          this.error.set(err.error?.message || 'Failed to load roadmap. Please try again.');
          this.loading.set(false);
        }
      }
    });
  }

  generateRoadmap(confirmNeeded = false) {
    if (confirmNeeded) {
      const ok = confirm('Are you sure you want to regenerate this roadmap? All your checked items and phase notes will be permanently deleted.');
      if (!ok) return;
    }

    this.generating.set(true);
    this.error.set(null);
    this.loading.set(true);

    this.ideaService.generateRoadmap(this.ideaId).subscribe({
      next: (res) => {
        this.ideaTitle.set(res.ideaTitle);
        this.ideaDescription.set(res.ideaDescription);
        this.revenueModel.set(res.revenueModel || 'Not Specified');
        this.parseTechStack(res.techStackJson);
        this.phases.set(this.preparePhases(res.phases));
        
        this.generating.set(false);
        this.loading.set(false);
        this.loadChatHistory();
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Failed to generate roadmap via AI. Please try again.');
        this.generating.set(false);
        this.loading.set(false);
      }
    });
  }

  private parseTechStack(techStackJson: string) {
    if (!techStackJson) return;
    try {
      const parsed = JSON.parse(techStackJson);
      this.parsedTechStack.set({
        frontend: parsed.Frontend || parsed.frontend || 'Angular',
        backend: parsed.Backend || parsed.backend || '.NET Core',
        database: parsed.Database || parsed.database || 'SQLite',
        ai: parsed.Ai || parsed.ai || 'Groq API',
        hosting: parsed.Hosting || parsed.hosting || 'Localhost'
      });
    } catch (e) {
      console.warn('Failed to parse tech stack JSON', e);
    }
  }

  private preparePhases(rawPhases: any[]): any[] {
    return rawPhases.map(p => {
      // Split description by period to create tasks
      const sentences = p.description.split('.')
        .map((s: string) => s.trim())
        .filter((s: string) => s.length > 3);
        
      const tasks = sentences.map((s: string, idx: number) => ({
        id: idx,
        text: s,
        done: p.isCompleted
      }));

      return {
        id: p.id,
        phaseNumber: p.phaseNumber,
        title: p.title,
        desc: p.description,
        estWeeks: p.estimatedWeeks,
        status: p.status, // Done, InProgress, NotStarted
        tasks: tasks,
        notes: p.notes || ''
      };
    });
  }

  toggleStatus(phase: any) {
    let nextStatus = 'NotStarted';
    let isCompleted = false;

    if (phase.status === 'NotStarted') {
      nextStatus = 'InProgress';
      isCompleted = false;
    } else if (phase.status === 'InProgress') {
      nextStatus = 'Done';
      isCompleted = true;
    } else {
      nextStatus = 'NotStarted';
      isCompleted = false;
    }

    phase.status = nextStatus;
    phase.tasks.forEach((t: any) => t.done = isCompleted);

    this.ideaService.updatePhase(this.ideaId, phase.id, { status: nextStatus, isCompleted: isCompleted }).subscribe({
      next: () => {
        this.phases.set([...this.phases()]);
      },
      error: (err) => {
        console.error('Failed to update phase status', err);
      }
    });
  }

  toggleTask(phase: any, task: any) {
    task.done = !task.done;
    
    // Update phase completion based on task checkbox status
    const allDone = phase.tasks.every((t: any) => t.done);
    const anyDone = phase.tasks.some((t: any) => t.done);
    
    const isCompleted = allDone;
    const nextStatus = allDone ? 'Done' : (anyDone ? 'InProgress' : 'NotStarted');
    
    phase.status = nextStatus;
    
    this.ideaService.updatePhase(this.ideaId, phase.id, { isCompleted: isCompleted, status: nextStatus }).subscribe({
      next: () => {
        this.phases.set([...this.phases()]);
      },
      error: (err) => {
        console.error('Failed to update phase task status', err);
      }
    });
  }

  updateNotes(phase: any, event: any) {
    const val = event.target.value;
    if (phase.notes === val) return;
    
    phase.notes = val;
    this.ideaService.updatePhase(this.ideaId, phase.id, { notes: val }).subscribe({
      error: (err) => {
        console.error('Failed to update phase notes', err);
      }
    });
  }

  // Chat Section
  loadChatHistory() {
    this.ideaService.getRoadmapChat(this.ideaId).subscribe({
      next: (msgs) => {
        if (msgs && msgs.length > 0) {
          this.chatMessages.set(msgs.map(m => ({
            role: m.role as 'assistant' | 'user',
            content: m.content
          })));
        } else {
          // Default greeting
          this.chatMessages.set([
            { role: 'assistant', content: `Hi! I see you're working on the roadmap for "${this.ideaTitle()}". What do you need help with? I can write code, plan architecture, or draft a DB schema.` }
          ]);
        }
      },
      error: (err) => {
        console.error('Failed to load chat history', err);
      }
    });
  }

  sendMessage() {
    const text = this.chatInput().trim();
    if (!text || this.isChatLoading()) return;

    this.chatMessages.update(msgs => [...msgs, { role: 'user', content: text }]);
    this.chatInput.set('');
    this.isChatLoading.set(true);

    this.ideaService.sendRoadmapChat(this.ideaId, text).subscribe({
      next: (res) => {
        this.chatMessages.update(msgs => [...msgs, { role: 'assistant', content: res.reply }]);
        this.isChatLoading.set(false);
      },
      error: (err) => {
        this.chatMessages.update(msgs => [...msgs, { role: 'assistant', content: 'Sorry, I encountered an error. Please try again.' }]);
        this.isChatLoading.set(false);
        console.error('Chat error', err);
      }
    });
  }
}
