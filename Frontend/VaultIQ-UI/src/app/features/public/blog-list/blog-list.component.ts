import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SeoService } from '../../../core/services/seo.service';

export interface BlogPostMeta {
  title: string;
  slug: string;
  excerpt: string;
  date: string;
}

@Component({
  selector: 'app-blog-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="min-h-screen bg-gray-50 pt-24 pb-12 px-4 sm:px-6 lg:px-8">
      <div class="max-w-3xl mx-auto">
        <h1 class="text-4xl font-extrabold text-gray-900 tracking-tight mb-8">VaultIQ Blog</h1>
        <p class="text-xl text-gray-500 mb-12">Actionable insights on AI, startup validation, and market trends.</p>
        
        <div class="space-y-8">
          @for (post of posts; track post.slug) {
            <article class="bg-white p-6 rounded-2xl shadow-sm border border-gray-100 hover:shadow-md transition-shadow">
              <time class="text-sm text-gray-500 mb-2 block">{{ post.date | date:'mediumDate' }}</time>
              <h2 class="text-2xl font-bold text-gray-900 mb-3">
                <a [routerLink]="['/blog', post.slug]" class="hover:text-purple-600 transition-colors">{{ post.title }}</a>
              </h2>
              <p class="text-gray-600 mb-4">{{ post.excerpt }}</p>
              <a [routerLink]="['/blog', post.slug]" class="text-purple-600 font-semibold hover:text-purple-700">Read article &rarr;</a>
            </article>
          }
        </div>
      </div>
    </div>
  `
})
export class BlogListComponent implements OnInit {
  posts: BlogPostMeta[] = [
    {
      title: 'Top 10 startup ideas for Indian developers in 2025',
      slug: 'startup-ideas-2025',
      excerpt: 'Discover the most lucrative AI and SaaS opportunities specifically tailored for the booming Indian market.',
      date: '2026-05-29'
    },
    {
      title: 'How to validate your startup idea in 3 days',
      slug: 'validate-startup-idea',
      excerpt: 'Stop wasting months building features nobody wants. Learn the 3-day validation sprint used by YC founders.',
      date: '2026-05-25'
    }
  ];

  constructor(private seoService: SeoService) {}

  ngOnInit() {
    this.seoService.generateTags({
      title: 'Blog',
      description: 'Actionable insights on AI, startup validation, and market trends.',
      slug: 'blog'
    });
  }
}
