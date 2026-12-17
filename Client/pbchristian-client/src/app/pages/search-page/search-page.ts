import { ChangeDetectionStrategy, Component, effect, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ArticleCard } from '../../components/article-card/article-card';
import { Icon } from '../../components/icon/icon';
import { SeoService } from '../../core/seo/seo.service';
import { ArticleSummary, Paged } from '../../interfaces/content';
import { ContentService } from '../../services/content.service';
import { LocaleStore } from '../../stores/locale.store';

// /search?q=… — full-text search over both languages. Not indexed (noindex): result pages are thin
// duplicates of article content; the WebSite JSON-LD still advertises it as the site search.
@Component({
  selector: 'app-search-page',
  imports: [ArticleCard, Icon],
  templateUrl: './search-page.html',
  styleUrl: './search-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SearchPage {
  private readonly localeStore = inject(LocaleStore);
  private readonly contentService = inject(ContentService);
  private readonly router = inject(Router);
  private readonly seo = inject(SeoService);

  /** Bound from ?q= (withComponentInputBinding). */
  readonly q = input<string | undefined>();

  protected readonly t = this.localeStore.t;
  protected readonly result = signal<Paged<ArticleSummary> | undefined>(undefined);

  constructor() {
    effect(() => {
      const q = this.q()?.trim();
      this.result.set(undefined);
      if (!q) return;
      this.contentService.getArticles({ q, pageSize: 50 }).subscribe({
        next: (result) => this.result.set(result),
        error: () => this.result.set({ items: [], total: 0, page: 1, pageSize: 50 }),
      });
    });

    effect(() => {
      const t = this.t();
      this.seo.update({ title: t.seo.searchTitle, description: t.seo.siteDescription, path: '/search', noindex: true });
    });
  }

  submit(event: Event, value: string): void {
    event.preventDefault();
    const q = value.trim();
    this.router.navigate([], { queryParams: q ? { q } : {} });
  }
}
