import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SeoService } from '../../../core/services/seo.service';

@Component({
  selector: 'app-landing',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="min-h-screen bg-gray-50 overflow-hidden relative selection:bg-purple-300 selection:text-purple-900">
      
      <!-- Navbar (Transparent) -->
      <nav class="absolute top-0 w-full z-50 flex items-center justify-between px-6 py-6 md:px-12">
        <div class="flex items-center gap-2">
          <div class="w-8 h-8 rounded-lg bg-gradient-to-br from-purple-600 to-indigo-600 flex items-center justify-center shadow-lg">
            <svg class="w-5 h-5 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 10V3L4 14h7v7l9-11h-7z" /></svg>
          </div>
          <span class="text-xl font-bold text-gray-900 tracking-tight">VaultIQ</span>
        </div>
        <div class="hidden md:flex gap-8 text-sm font-medium text-gray-600">
          <a href="#how-it-works" class="hover:text-purple-600 transition-colors">How it works</a>
          <a href="#features" class="hover:text-purple-600 transition-colors">Features</a>
          <a routerLink="/pricing" class="hover:text-purple-600 transition-colors">Pricing</a>
          <a routerLink="/blog" class="hover:text-purple-600 transition-colors">Blog</a>
        </div>
        <div class="flex gap-4">
          <a routerLink="/login" class="hidden md:inline-flex items-center justify-center px-5 py-2.5 text-sm font-semibold text-gray-900 hover:text-purple-700 transition-colors">Log in</a>
          <a routerLink="/register" class="inline-flex items-center justify-center px-5 py-2.5 text-sm font-semibold text-white bg-gray-900 hover:bg-gray-800 rounded-full shadow-sm transition-all hover:shadow-md">Get Started</a>
        </div>
      </nav>

      <!-- Section 1: Hero with Animated Orbs -->
      <section class="relative pt-32 pb-20 md:pt-48 md:pb-32 px-6 flex flex-col items-center text-center z-10 min-h-[90vh] justify-center">
        <!-- Animated Background Orbs -->
        <div class="absolute top-1/2 left-1/2 -translate-x-1/2 -translate-y-1/2 w-full max-w-4xl h-full -z-10 pointer-events-none opacity-60">
          <div class="absolute top-0 left-1/4 w-72 h-72 bg-purple-400 rounded-full mix-blend-multiply filter blur-3xl opacity-70 animate-blob"></div>
          <div class="absolute top-0 right-1/4 w-72 h-72 bg-indigo-400 rounded-full mix-blend-multiply filter blur-3xl opacity-70 animate-blob animation-delay-2000"></div>
          <div class="absolute -bottom-8 left-1/2 w-72 h-72 bg-pink-400 rounded-full mix-blend-multiply filter blur-3xl opacity-70 animate-blob animation-delay-4000"></div>
        </div>

        <div class="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-white/60 backdrop-blur-md border border-gray-200/50 text-sm font-medium text-gray-800 mb-8 shadow-sm">
          <span class="flex h-2 w-2 rounded-full bg-green-500"></span>
          VaultIQ 2.0 is live! 🚀
        </div>

        <h1 class="text-5xl md:text-7xl font-extrabold text-gray-900 tracking-tight max-w-4xl leading-[1.1] mb-6">
          Find your next big <br class="hidden md:block"/> 
          <span class="text-transparent bg-clip-text bg-gradient-to-r from-purple-600 via-indigo-600 to-pink-500">startup idea</span> in seconds.
        </h1>
        
        <p class="text-xl text-gray-600 max-w-2xl mb-10 leading-relaxed font-medium">
          Stop guessing what the market wants. VaultIQ uses AI and real-time Google Trends to generate highly validated, lucrative business ideas tailored to your exact skills.
        </p>

        <div class="flex flex-col sm:flex-row gap-4 w-full sm:w-auto">
          <a routerLink="/register" class="inline-flex items-center justify-center px-8 py-4 text-base font-bold text-white bg-purple-600 hover:bg-purple-700 rounded-full shadow-lg shadow-purple-500/30 transition-all hover:-translate-y-1">
            Generate My Idea
            <svg class="ml-2 w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 8l4 4m0 0l-4 4m4-4H3" /></svg>
          </a>
          <a href="#how-it-works" class="inline-flex items-center justify-center px-8 py-4 text-base font-bold text-gray-700 bg-white hover:bg-gray-50 border border-gray-200 rounded-full shadow-sm transition-all">
            See how it works
          </a>
        </div>
      </section>

      <!-- Section 2: Marquee -->
      <section class="py-10 border-y border-gray-200/50 bg-white/50 backdrop-blur-sm overflow-hidden flex whitespace-nowrap">
        <div class="animate-marquee flex items-center gap-16 px-8 min-w-full">
          <span class="text-gray-400 font-bold text-2xl uppercase tracking-widest flex items-center gap-2"><svg class="w-8 h-8 text-gray-300" viewBox="0 0 24 24" fill="currentColor"><path d="M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-1 17.93c-3.95-.49-7-3.85-7-7.93 0-.62.08-1.21.21-1.79L9 15v1c0 1.1.9 2 2 2v1.93zm6.9-2.54c-.26-.81-1-1.39-1.9-1.39h-1v-3c0-.55-.45-1-1-1H8v-2h2c.55 0 1-.45 1-1V7h2c1.1 0 2-.9 2-2v-.41c2.93 1.19 5 4.06 5 7.41 0 2.08-.8 3.97-2.1 5.39z"/></svg> GLOBAL DATA</span>
          <span class="text-gray-400 font-bold text-2xl uppercase tracking-widest flex items-center gap-2"><svg class="w-8 h-8 text-gray-300" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 10V3L4 14h7v7l9-11h-7z"></path></svg> AI POWERED</span>
          <span class="text-gray-400 font-bold text-2xl uppercase tracking-widest">📈 TREND ANALYSIS</span>
          <span class="text-gray-400 font-bold text-2xl uppercase tracking-widest flex items-center gap-2"><svg class="w-8 h-8 text-gray-300" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z"></path></svg> VALIDATED</span>
          <span class="text-gray-400 font-bold text-2xl uppercase tracking-widest">🇮🇳 BUILT FOR INDIA</span>
        </div>
        <!-- Duplicate for seamless loop -->
        <div class="animate-marquee flex items-center gap-16 px-8 min-w-full" aria-hidden="true">
          <span class="text-gray-400 font-bold text-2xl uppercase tracking-widest flex items-center gap-2"><svg class="w-8 h-8 text-gray-300" viewBox="0 0 24 24" fill="currentColor"><path d="M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-1 17.93c-3.95-.49-7-3.85-7-7.93 0-.62.08-1.21.21-1.79L9 15v1c0 1.1.9 2 2 2v1.93zm6.9-2.54c-.26-.81-1-1.39-1.9-1.39h-1v-3c0-.55-.45-1-1-1H8v-2h2c.55 0 1-.45 1-1V7h2c1.1 0 2-.9 2-2v-.41c2.93 1.19 5 4.06 5 7.41 0 2.08-.8 3.97-2.1 5.39z"/></svg> GLOBAL DATA</span>
          <span class="text-gray-400 font-bold text-2xl uppercase tracking-widest flex items-center gap-2"><svg class="w-8 h-8 text-gray-300" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 10V3L4 14h7v7l9-11h-7z"></path></svg> AI POWERED</span>
          <span class="text-gray-400 font-bold text-2xl uppercase tracking-widest">📈 TREND ANALYSIS</span>
          <span class="text-gray-400 font-bold text-2xl uppercase tracking-widest flex items-center gap-2"><svg class="w-8 h-8 text-gray-300" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z"></path></svg> VALIDATED</span>
          <span class="text-gray-400 font-bold text-2xl uppercase tracking-widest">🇮🇳 BUILT FOR INDIA</span>
        </div>
      </section>

      <!-- Section 3: How it Works (4 Steps) -->
      <section id="how-it-works" class="py-24 px-6 max-w-7xl mx-auto">
        <div class="text-center mb-16">
          <h2 class="text-sm font-bold tracking-widest text-purple-600 uppercase mb-3">The Process</h2>
          <h3 class="text-3xl md:text-5xl font-extrabold text-gray-900">From zero to validated in 4 steps.</h3>
        </div>

        <div class="grid md:grid-cols-4 gap-8">
          <div class="relative bg-white p-8 rounded-3xl shadow-sm border border-gray-100 flex flex-col items-start">
            <div class="w-12 h-12 bg-purple-100 text-purple-600 rounded-full flex items-center justify-center font-bold text-xl mb-6">1</div>
            <h4 class="text-xl font-bold text-gray-900 mb-3">Tell us about you</h4>
            <p class="text-gray-600">Input your skills, budget, and interests. We create a profile tailored strictly to your unfair advantages.</p>
          </div>
          <div class="relative bg-white p-8 rounded-3xl shadow-sm border border-gray-100 flex flex-col items-start mt-0 md:mt-8">
            <div class="w-12 h-12 bg-indigo-100 text-indigo-600 rounded-full flex items-center justify-center font-bold text-xl mb-6">2</div>
            <h4 class="text-xl font-bold text-gray-900 mb-3">AI Generation</h4>
            <p class="text-gray-600">Our Claude 3.5 Sonnet engine crafts unique, gap-filling SaaS and startup ideas instantly.</p>
          </div>
          <div class="relative bg-white p-8 rounded-3xl shadow-sm border border-gray-100 flex flex-col items-start mt-0 md:mt-16">
            <div class="w-12 h-12 bg-pink-100 text-pink-600 rounded-full flex items-center justify-center font-bold text-xl mb-6">3</div>
            <h4 class="text-xl font-bold text-gray-900 mb-3">Trend Validation</h4>
            <p class="text-gray-600">We cross-reference every idea against live Google Trends data to ensure real market demand.</p>
          </div>
          <div class="relative bg-white p-8 rounded-3xl shadow-sm border border-gray-100 flex flex-col items-start mt-0 md:mt-24">
            <div class="w-12 h-12 bg-green-100 text-green-600 rounded-full flex items-center justify-center font-bold text-xl mb-6">4</div>
            <h4 class="text-xl font-bold text-gray-900 mb-3">Build & Launch</h4>
            <p class="text-gray-600">Get a step-by-step MVP roadmap and a tech-stack recommendation to start building today.</p>
          </div>
        </div>
      </section>

      <!-- Section 4: Features Bento Grid -->
      <section id="features" class="py-24 px-6 max-w-7xl mx-auto">
        <div class="text-center mb-16">
          <h2 class="text-3xl md:text-5xl font-extrabold text-gray-900">Everything you need to launch.</h2>
          <p class="mt-4 text-xl text-gray-600">Stop guessing. Start building with data-backed confidence.</p>
        </div>

        <div class="grid grid-cols-1 md:grid-cols-4 gap-6 auto-rows-[280px]">
          <!-- Box 1 -->
          <div class="md:col-span-2 bg-gradient-to-br from-gray-900 to-gray-800 rounded-[2rem] p-10 text-white flex flex-col justify-between overflow-hidden relative group">
            <div class="z-10">
              <h3 class="text-2xl font-bold mb-2">Live Opportunity Scores</h3>
              <p class="text-gray-400 max-w-sm">We aggregate search volume, competition density, and trend momentum into one simple score (0-100).</p>
            </div>
            <!-- Decorative chart -->
            <div class="absolute -bottom-10 -right-10 w-72 h-48 bg-purple-500/20 blur-2xl rounded-full group-hover:bg-purple-500/30 transition-all duration-700"></div>
          </div>

          <!-- Box 2 -->
          <div class="md:col-span-1 bg-white border border-gray-200 rounded-[2rem] p-8 flex flex-col justify-between hover:border-purple-300 transition-colors">
            <div class="w-10 h-10 bg-blue-100 rounded-xl flex items-center justify-center mb-4">
               <svg class="w-6 h-6 text-blue-600" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10" /></svg>
            </div>
            <div>
              <h3 class="text-xl font-bold text-gray-900 mb-2">Tech Stack Gen</h3>
              <p class="text-sm text-gray-600">Tailored frameworks based on your skills.</p>
            </div>
          </div>

          <!-- Box 3 -->
          <div class="md:col-span-1 bg-purple-100 rounded-[2rem] p-8 flex flex-col justify-between text-purple-900">
            <h3 class="text-4xl font-black mb-2">3x</h3>
            <p class="text-sm font-medium">Faster validation compared to manual research.</p>
          </div>

          <!-- Box 4 -->
          <div class="md:col-span-1 bg-pink-100 rounded-[2rem] p-8 flex flex-col justify-between text-pink-900">
            <h3 class="text-xl font-bold mb-2">Save & Refine</h3>
            <p class="text-sm font-medium">Iterate on your ideas securely in the Vault.</p>
          </div>

          <!-- Box 5 -->
          <div class="md:col-span-3 bg-white border border-gray-200 rounded-[2rem] p-10 flex flex-col justify-center relative overflow-hidden group">
            <div class="z-10 max-w-md">
              <h3 class="text-3xl font-bold text-gray-900 mb-4">Powered by Claude 3.5</h3>
              <p class="text-gray-600">State-of-the-art reasoning to generate niche, high-value B2B and SaaS ideas that generic LLMs miss.</p>
            </div>
            <div class="absolute right-0 top-0 h-full w-1/3 bg-gradient-to-l from-indigo-50 to-transparent pointer-events-none"></div>
          </div>
        </div>
      </section>

      <!-- Section 5: Testimonials -->
      <section class="py-24 bg-white border-y border-gray-200">
        <div class="max-w-7xl mx-auto px-6">
          <h2 class="text-3xl md:text-4xl font-extrabold text-center text-gray-900 mb-16">Loved by builders.</h2>
          <div class="grid md:grid-cols-3 gap-8">
            <div class="bg-gray-50 p-8 rounded-3xl border border-gray-100">
              <div class="flex items-center gap-1 text-yellow-400 mb-4">★★★★★</div>
              <p class="text-gray-700 mb-6 italic">"I was stuck in tutorial hell building generic to-do apps. VaultIQ gave me an idea for a local inventory SaaS. I built it, and now I have 4 paying clients."</p>
              <div class="font-bold text-gray-900">Rahul S.</div>
              <div class="text-sm text-gray-500">Full-Stack Developer</div>
            </div>
            <div class="bg-gray-50 p-8 rounded-3xl border border-gray-100">
              <div class="flex items-center gap-1 text-yellow-400 mb-4">★★★★★</div>
              <p class="text-gray-700 mb-6 italic">"The Opportunity Score feature is a game changer. It stopped me from building a highly saturated app and pointed me to a blue-ocean niche."</p>
              <div class="font-bold text-gray-900">Priya M.</div>
              <div class="text-sm text-gray-500">Indie Hacker</div>
            </div>
            <div class="bg-gray-50 p-8 rounded-3xl border border-gray-100">
              <div class="flex items-center gap-1 text-yellow-400 mb-4">★★★★★</div>
              <p class="text-gray-700 mb-6 italic">"Finally, an AI tool that actually understands the Indian market and pricing dynamics. Highly recommend for any dev looking to launch."</p>
              <div class="font-bold text-gray-900">Amit K.</div>
              <div class="text-sm text-gray-500">Startup Founder</div>
            </div>
          </div>
        </div>
      </section>

      <!-- Section 6: Pricing Snapshot (linking to /pricing) -->
      <section class="py-24 px-6 max-w-4xl mx-auto text-center">
        <h2 class="text-3xl font-extrabold text-gray-900 mb-6">Simple, transparent pricing.</h2>
        <p class="text-xl text-gray-600 mb-10">Start for free. Upgrade when you need unlimited power.</p>
        <div class="flex justify-center gap-4">
          <div class="bg-white p-8 rounded-3xl border border-gray-200 shadow-sm text-left flex-1 max-w-sm">
            <h3 class="text-2xl font-bold text-gray-900 mb-2">Free</h3>
            <p class="text-4xl font-black text-gray-900 mb-6">₹0<span class="text-lg text-gray-500 font-medium">/mo</span></p>
            <ul class="space-y-3 mb-8 text-gray-600">
              <li class="flex items-center gap-2">✓ 5 ideas/month</li>
              <li class="flex items-center gap-2">✓ Basic opportunity score</li>
              <li class="flex items-center gap-2">✓ Save up to 3 ideas</li>
            </ul>
            <a routerLink="/register" class="block w-full py-3 px-4 bg-gray-900 text-white text-center font-bold rounded-xl hover:bg-gray-800 transition-colors">Start Free</a>
          </div>
          <div class="bg-gradient-to-b from-purple-900 to-indigo-900 p-8 rounded-3xl border border-purple-700 shadow-xl text-left flex-1 max-w-sm transform scale-105 relative">
            <div class="absolute -top-4 left-1/2 -translate-x-1/2 bg-gradient-to-r from-pink-500 to-purple-500 text-white px-3 py-1 text-xs font-bold uppercase rounded-full tracking-wider">Most Popular</div>
            <h3 class="text-2xl font-bold text-white mb-2">Pro</h3>
            <p class="text-4xl font-black text-white mb-6">₹999<span class="text-lg text-purple-200 font-medium">/mo</span></p>
            <ul class="space-y-3 mb-8 text-purple-100">
              <li class="flex items-center gap-2">✓ Unlimited ideas</li>
              <li class="flex items-center gap-2">✓ Live trend anchoring</li>
              <li class="flex items-center gap-2">✓ MVP roadmaps</li>
            </ul>
            <a routerLink="/pricing" class="block w-full py-3 px-4 bg-white text-purple-900 text-center font-bold rounded-xl hover:bg-gray-50 transition-colors">View all plans</a>
          </div>
        </div>
      </section>

      <!-- Section 7: CTA Banner -->
      <section class="py-20 px-6">
        <div class="max-w-5xl mx-auto bg-gray-900 rounded-[3rem] p-12 md:p-20 text-center relative overflow-hidden">
          <div class="absolute top-0 right-0 w-96 h-96 bg-purple-600 rounded-full mix-blend-screen filter blur-[100px] opacity-40"></div>
          <div class="absolute bottom-0 left-0 w-96 h-96 bg-pink-600 rounded-full mix-blend-screen filter blur-[100px] opacity-40"></div>
          
          <h2 class="text-4xl md:text-5xl font-extrabold text-white mb-6 relative z-10">Stop building in the dark.</h2>
          <p class="text-xl text-gray-300 mb-10 max-w-2xl mx-auto relative z-10">Join thousands of developers launching validated, high-growth startups with VaultIQ.</p>
          <a routerLink="/onboarding" class="inline-flex items-center justify-center px-10 py-5 text-lg font-bold text-gray-900 bg-white hover:bg-gray-50 rounded-full shadow-2xl transition-transform hover:scale-105 relative z-10">
            Generate your first idea free
          </a>
        </div>
      </section>

      <!-- Section 8: Footer -->
      <footer class="bg-white border-t border-gray-200 pt-16 pb-8 px-6">
        <div class="max-w-7xl mx-auto grid grid-cols-2 md:grid-cols-4 gap-8 mb-12">
          <div class="col-span-2">
            <div class="flex items-center gap-2 mb-4">
              <div class="w-6 h-6 rounded-md bg-purple-600 flex items-center justify-center"><svg class="w-3 h-3 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 10V3L4 14h7v7l9-11h-7z" /></svg></div>
              <span class="text-lg font-bold text-gray-900">VaultIQ</span>
            </div>
            <p class="text-gray-500 max-w-xs">The AI-powered startup idea generator and market research platform.</p>
          </div>
          <div>
            <h4 class="font-bold text-gray-900 mb-4">Product</h4>
            <ul class="space-y-2 text-gray-500 text-sm">
              <li><a routerLink="/pricing" class="hover:text-purple-600">Pricing</a></li>
              <li><a href="#features" class="hover:text-purple-600">Features</a></li>
              <li><a routerLink="/blog" class="hover:text-purple-600">Blog</a></li>
            </ul>
          </div>
          <div>
            <h4 class="font-bold text-gray-900 mb-4">Legal</h4>
            <ul class="space-y-2 text-gray-500 text-sm">
              <li><a href="#" class="hover:text-purple-600">Privacy Policy</a></li>
              <li><a href="#" class="hover:text-purple-600">Terms of Service</a></li>
            </ul>
          </div>
        </div>
        <div class="max-w-7xl mx-auto border-t border-gray-100 pt-8 flex flex-col md:flex-row items-center justify-between text-sm text-gray-400">
          <p>© 2026 VaultIQ. All rights reserved.</p>
          <div class="flex gap-4 mt-4 md:mt-0">
            <a href="#" class="hover:text-gray-600">Twitter</a>
            <a href="#" class="hover:text-gray-600">LinkedIn</a>
          </div>
        </div>
      </footer>
    </div>
  `,
  styles: [`
    @keyframes blob {
      0% { transform: translate(0px, 0px) scale(1); }
      33% { transform: translate(30px, -50px) scale(1.1); }
      66% { transform: translate(-20px, 20px) scale(0.9); }
      100% { transform: translate(0px, 0px) scale(1); }
    }
    .animate-blob {
      animation: blob 7s infinite;
    }
    .animation-delay-2000 {
      animation-delay: 2s;
    }
    .animation-delay-4000 {
      animation-delay: 4s;
    }
    
    @keyframes marquee {
      0% { transform: translateX(0%); }
      100% { transform: translateX(-100%); }
    }
    .animate-marquee {
      animation: marquee 25s linear infinite;
    }
  `]
})
export class LandingComponent implements OnInit {
  constructor(private seoService: SeoService) {}

  ngOnInit() {
    this.seoService.generateTags({
      title: 'AI Startup Idea Generator for Indian Developers',
      description: 'Discover, validate, and build the next big thing in India. VaultIQ uses AI and real-time Google Trends to find lucrative startup opportunities tailored for your skills.',
      slug: ''
    });
    this.seoService.injectSoftwareApplicationSchema();
  }
}
