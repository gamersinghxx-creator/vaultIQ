import { Injectable, Inject } from '@angular/core';
import { Meta, Title } from '@angular/platform-browser';
import { DOCUMENT } from '@angular/common';

export interface SeoConfig {
  title: string;
  description: string;
  image?: string;
  slug?: string;
  type?: 'website' | 'article';
}

@Injectable({
  providedIn: 'root'
})
export class SeoService {
  private readonly baseUrl = 'https://vaultiq.com'; // In production, this would be the real domain

  constructor(
    private title: Title,
    private meta: Meta,
    @Inject(DOCUMENT) private document: Document
  ) {}

  generateTags(config: SeoConfig): void {
    const defaultImage = `${this.baseUrl}/assets/images/og-default.jpg`;
    
    // Set standard title & description
    this.title.setTitle(`${config.title} | VaultIQ`);
    this.meta.updateTag({ name: 'description', content: config.description });

    // Open Graph
    this.meta.updateTag({ property: 'og:type', content: config.type || 'website' });
    this.meta.updateTag({ property: 'og:site_name', content: 'VaultIQ' });
    this.meta.updateTag({ property: 'og:title', content: config.title });
    this.meta.updateTag({ property: 'og:description', content: config.description });
    this.meta.updateTag({ property: 'og:image', content: config.image || defaultImage });
    this.meta.updateTag({ property: 'og:url', content: `${this.baseUrl}/${config.slug || ''}` });

    // Twitter
    this.meta.updateTag({ name: 'twitter:card', content: 'summary_large_image' });
    this.meta.updateTag({ name: 'twitter:title', content: config.title });
    this.meta.updateTag({ name: 'twitter:description', content: config.description });
    this.meta.updateTag({ name: 'twitter:image', content: config.image || defaultImage });
  }

  injectStructuredData(schema: any): void {
    const existingScript = this.document.head.querySelector('script[type="application/ld+json"]');
    if (existingScript) {
      existingScript.remove();
    }
    
    const script = this.document.createElement('script');
    script.type = 'application/ld+json';
    script.text = JSON.stringify(schema);
    this.document.head.appendChild(script);
  }

  // Predefined schema for the landing page
  injectSoftwareApplicationSchema(): void {
    const schema = {
      "@context": "https://schema.org",
      "@type": "SoftwareApplication",
      "name": "VaultIQ",
      "operatingSystem": "Web",
      "applicationCategory": "BusinessApplication",
      "aggregateRating": {
        "@type": "AggregateRating",
        "ratingValue": "4.9",
        "ratingCount": "1205"
      },
      "offers": {
        "@type": "Offer",
        "price": "999",
        "priceCurrency": "INR"
      },
      "description": "AI-powered startup idea generator and market research platform for Indian developers."
    };
    this.injectStructuredData(schema);
  }
}
