import { Component, OnInit, inject, PLATFORM_ID, SecurityContext } from '@angular/core';
import { CommonModule, isPlatformBrowser } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { SeoService } from '../../../core/services/seo.service';
import { marked } from 'marked';
import DOMPurify from 'dompurify';
import { firstValueFrom } from 'rxjs';

@Component({
  selector: 'app-blog-post',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="min-h-screen bg-white pt-24 pb-12 px-4 sm:px-6 lg:px-8">
      <div class="max-w-3xl mx-auto">
        <a routerLink="/blog" class="text-purple-600 font-semibold hover:text-purple-700 mb-8 inline-block">&larr; Back to Blog</a>
        
        @if (loading) {
          <div class="animate-pulse space-y-4">
            <div class="h-8 bg-gray-200 rounded w-3/4"></div>
            <div class="h-4 bg-gray-200 rounded w-1/4 mb-8"></div>
            <div class="h-4 bg-gray-200 rounded w-full"></div>
            <div class="h-4 bg-gray-200 rounded w-full"></div>
            <div class="h-4 bg-gray-200 rounded w-5/6"></div>
          </div>
        } @else if (error) {
          <div class="bg-red-50 text-red-700 p-4 rounded-lg">
            Failed to load article. It may have been moved or deleted.
          </div>
        } @else {
          <!-- We use Tailwind Typography plugin classes implicitly here via custom styles, or just raw HTML output -->
          <article class="prose prose-lg prose-purple max-w-none" [innerHTML]="content"></article>
        }
      </div>
    </div>
  `,
  styles: [`
    /* Simple prose styles since we aren't pulling in @tailwindcss/typography */
    ::ng-deep .prose h1 { font-size: 2.25rem; font-weight: 800; margin-bottom: 1.5rem; color: #111827; }
    ::ng-deep .prose h2 { font-size: 1.5rem; font-weight: 700; margin-top: 2rem; margin-bottom: 1rem; color: #1f2937; }
    ::ng-deep .prose p { margin-bottom: 1.25rem; line-height: 1.75; color: #4b5563; }
    ::ng-deep .prose a { color: #7c3aed; text-decoration: underline; }
    ::ng-deep .prose strong { font-weight: 600; color: #111827; }
  `]
})
export class BlogPostComponent implements OnInit {
  content: SafeHtml = '';
  loading = true;
  error = false;
  
  private platformId = inject(PLATFORM_ID);

  constructor(
    private route: ActivatedRoute,
    private http: HttpClient,
    private sanitizer: DomSanitizer,
    private seoService: SeoService
  ) {}

  async ngOnInit() {
    const slug = this.route.snapshot.paramMap.get('slug');
    if (!slug) return;

    try {
      // In SSR, we need absolute URLs for HttpClient if not configured otherwise, 
      // but Angular 17+ SSR handles relative requests intelligently.
      // We fetch from the public folder.
      const rawMarkdown = await firstValueFrom(this.http.get(`/content/blog/${slug}.md`, { responseType: 'text' }));
      
      // Parse frontmatter manually (very basic parser)
      const frontmatterRegex = /---[\s\S]*?---/;
      const match = rawMarkdown.match(frontmatterRegex);
      
      let body = rawMarkdown;
      let title = slug.replace(/-/g, ' ');
      let excerpt = '';

      if (match) {
        const fm = match[0];
        body = rawMarkdown.replace(fm, '');
        
        const titleMatch = fm.match(/title:\s*(.*)/);
        if (titleMatch) title = titleMatch[1].trim();
        
        const excerptMatch = fm.match(/excerpt:\s*(.*)/);
        if (excerptMatch) excerpt = excerptMatch[1].trim();
      }

      // Convert Markdown to HTML
      const htmlContent = await marked.parse(body);
      
      // Sanitize
      let cleanHtml = htmlContent;
      if (isPlatformBrowser(this.platformId)) {
        cleanHtml = DOMPurify.sanitize(htmlContent);
      }
      
      this.content = this.sanitizer.bypassSecurityTrustHtml(cleanHtml);
      this.loading = false;

      // Inject SEO
      this.seoService.generateTags({
        title,
        description: excerpt || title,
        slug: `blog/${slug}`,
        type: 'article'
      });

    } catch (err) {
      console.error('Failed to load blog post', err);
      this.error = true;
      this.loading = false;
    }
  }
}
