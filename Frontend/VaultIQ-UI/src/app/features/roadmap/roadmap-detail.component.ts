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

  ideaId = this.route.snapshot.paramMap.get('id') || 'fake-id';

  phases = signal([
    {
      id: 1, title: 'Validate', desc: 'Market research and landing page smoke test', estWeeks: 2, status: 'Done',
      tasks: [{ id: 1, text: 'Define target audience avatar', done: true }, { id: 2, text: 'Set up Carrd landing page', done: true }, { id: 3, text: 'Run $50 FB Ads test', done: true }],
      notes: 'Got 45 signups with a $1.20 CAC. Validation successful!'
    },
    {
      id: 2, title: 'Build MVP', desc: 'Develop core feature set using Angular & .NET', estWeeks: 4, status: 'In Progress',
      tasks: [{ id: 4, text: 'Setup repo and DB', done: true }, { id: 5, text: 'Implement JWT Auth', done: true }, { id: 6, text: 'Build core AI generation loop', done: false }],
      notes: 'Stuck on connecting Claude to the backend...'
    },
    {
      id: 3, title: 'Launch', desc: 'Product Hunt and initial outreach', estWeeks: 2, status: 'Not Started',
      tasks: [{ id: 7, text: 'Create PH visuals', done: false }, { id: 8, text: 'Draft launch email to waitlist', done: false }],
      notes: ''
    },
    {
      id: 4, title: 'Grow', desc: 'SEO and programmatic marketing', estWeeks: 8, status: 'Not Started',
      tasks: [{ id: 9, text: 'Set up blog', done: false }, { id: 10, text: 'Cold email campaign setup', done: false }],
      notes: ''
    }
  ]);

  showClaudeModal = signal(false);
  
  // Chat state
  chatMessages = signal<ChatMessage[]>([
    { role: 'assistant', content: 'Hi! I see you\'re working on the "Build MVP" phase. What do you need help with? I can write code, plan architecture, or draft a DB schema.' }
  ]);
  chatInput = signal('');
  isChatLoading = signal(false);

  ngOnInit() {}

  toggleStatus(phase: any) {
    if (phase.status === 'Not Started') phase.status = 'In Progress';
    else if (phase.status === 'In Progress') phase.status = 'Done';
    else phase.status = 'Not Started';
    this.phases.set([...this.phases()]);
  }

  toggleTask(task: any) {
    task.done = !task.done;
  }

  sendMessage() {
    const text = this.chatInput().trim();
    if (!text || this.isChatLoading()) return;

    // Add user message
    this.chatMessages.update(msgs => [...msgs, { role: 'user', content: text }]);
    this.chatInput.set('');
    this.isChatLoading.set(true);

    // Call API
    this.ideaService.chat(this.ideaId, text).subscribe({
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
