import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { GeneratedIdea, GenerateIdeasRequest, RefineIdeaRequest } from '../models/idea.model';
import { Observable, tap, catchError, of } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class IdeaService {
  private apiUrl = 'http://localhost:5119/api/ideas';

  // State
  ideas = signal<GeneratedIdea[]>([]);
  loading = signal<boolean>(false);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) {}

  generateIdeas(request: GenerateIdeasRequest = {}): Observable<{ cached: boolean, ideas: GeneratedIdea[] }> {
    this.loading.set(true);
    this.error.set(null);
    return this.http.post<{ cached: boolean, ideas: GeneratedIdea[] }>(`${this.apiUrl}/generate`, request, { withCredentials: true }).pipe(
      tap({
        next: (response) => {
          this.ideas.set([...response.ideas, ...this.ideas()]);
          this.loading.set(false);
        },
        error: (err) => {
          this.error.set(err.error?.message || 'Failed to generate ideas');
          this.loading.set(false);
        }
      })
    );
  }

  getIdeas(page = 1, pageSize = 10): Observable<{ data: GeneratedIdea[], total: number }> {
    this.loading.set(true);
    return this.http.get<{ data: GeneratedIdea[], total: number }>(`${this.apiUrl}?page=${page}&pageSize=${pageSize}`, { withCredentials: true }).pipe(
      tap({
        next: (res) => {
          this.ideas.set(res.data);
          this.loading.set(false);
        },
        error: () => this.loading.set(false)
      })
    );
  }

  getIdea(id: string): Observable<GeneratedIdea> {
    return this.http.get<GeneratedIdea>(`${this.apiUrl}/${id}`, { withCredentials: true });
  }

  refineIdea(id: string, request: RefineIdeaRequest): Observable<{ message: string, idea: GeneratedIdea }> {
    return this.http.post<{ message: string, idea: GeneratedIdea }>(`${this.apiUrl}/${id}/refine`, request, { withCredentials: true });
  }

  chat(id: string, message: string): Observable<{ reply: string }> {
    return this.http.post<{ reply: string }>(`${this.apiUrl}/${id}/chat`, { message }, { withCredentials: true });
  }

  saveIdea(id: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.apiUrl}/${id}/save`, {}, { withCredentials: true });
  }

  getRoadmap(id: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}/roadmap`, { withCredentials: true });
  }

  generateRoadmap(id: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/${id}/roadmap/generate`, {}, { withCredentials: true });
  }

  updatePhase(ideaId: string, phaseId: number, data: { isCompleted?: boolean, notes?: string, status?: string }): Observable<any> {
    return this.http.patch<any>(`${this.apiUrl}/${ideaId}/roadmap/phases/${phaseId}`, data, { withCredentials: true });
  }

  getRoadmapChat(ideaId: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/${ideaId}/roadmap/chat`, { withCredentials: true });
  }

  sendRoadmapChat(ideaId: string, message: string): Observable<{ reply: string }> {
    return this.http.post<{ reply: string }>(`${this.apiUrl}/${ideaId}/roadmap/chat`, { message }, { withCredentials: true });
  }

  getUserRoadmaps(): Observable<any[]> {
    return this.http.get<any[]>(`http://localhost:5119/api/roadmaps`, { withCredentials: true });
  }
}
