import { ChangeDetectionStrategy, Component, computed, effect, inject, input, numberAttribute, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ArticleCard } from '../../components/article-card/article-card';
import { BreadcrumbItem, Breadcrumbs } from '../../components/breadcrumbs/breadcrumbs';
import { Icon } from '../../components/icon/icon';
import { injectNotFoundStatus } from '../../core/http/not-found';
import { SeoService } from '../../core/seo/seo.service';
import { SITE_URL } from '../../core/seo/site';
import { breadcrumbJsonLd } from '../../core/seo/structured-data';
import { ArticleSummary, CategoryNode, Paged } from '../../interfaces/content';
import { localizePath } from '../../shared/locale-path';
import { pick } from '../../shared/localized';
import { ContentService } from '../../services/content.service';
import { CategoryStore } from '../../stores/category.store';
import { LocaleStore } from '../../stores/locale.store';

const PAGE_SIZE = 20;

// /category/:slug (and /en/category/:slug): a section with its subsections and every article in
// it or below it, newest first, paginated with ?page=.
@Component({
  selector: 'app-category-page',
  imports: [ArticleCard, Breadcrumbs, Icon, RouterLink],
  templateUrl: './category-page.html',
  styleUrl: './category-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CategoryPage {
  private readonly localeStore = inject(LocaleStore);
  private readonly categoryStore = inject(CategoryStore);
  private readonly contentService = inject(ContentService);
  private readonly seo = inject(SeoService);
  private readonly setNotFound = injectNotFoundStatus();

  /** Bound from the route (withComponentInputBinding). */
  readonly slug = input.required<string>();
  readonly page = input(1, { transform: (value: unknown) => Math.max(1, numberAttribute(value, 1)) });

  protected readonly t = this.localeStore.t;
  protected readonly locale = this.localeStore.locale;
  protected readonly prefix = this.localeStore.prefix;
  protected readonly home = this.localeStore.home;

  /** undefined while the tree loads, null for an unknown slug. */
  protected readonly entry = computed(() => {
    if (!this.categoryStore.loaded()) return undefined;
    return this.categoryStore.bySlug(this.slug()) ?? null;
  });
  protected readonly articles = signal<Paged<ArticleSummary> | undefined>(undefined);
  protected readonly totalPages = computed(() => {
    const page = this.articles();
    return page ? Math.max(1, Math.ceil(page.total / page.pageSize)) : 1;
  });

  protected readonly crumbs = computed<BreadcrumbItem[]>(() => {
    const entry = this.entry();
    if (!entry) return [];
    return [
      { label: this.t().nav.home, link: this.home() },
      ...entry.path.map((node) => ({ label: this.name(node), link: `${this.prefix()}/category/${node.slug}` })),
    ];
  });

  constructor() {
    effect(() => {
      const slug = this.slug();
      const page = this.page();
      this.articles.set(undefined);
      this.contentService.getArticles({ category: slug, page, pageSize: PAGE_SIZE }).subscribe({
        next: (result) => this.articles.set(result),
        error: () => this.articles.set({ items: [], total: 0, page, pageSize: PAGE_SIZE }),
      });
    });

    effect(() => {
      const entry = this.entry();
      const t = this.t();
      const locale = this.locale();
      if (entry === undefined) return;
      const path = `/category/${this.slug()}`;

      if (entry === null) {
        this.setNotFound();
        this.seo.update({ title: t.seo.notFoundTitle, description: t.notFound.text, path, noindex: true });
        return;
      }

      const name = this.name(entry.node);
      const description = this.description(entry.node) || `${name} — ${t.seo.siteDescription}`;
      const page = this.page();
      this.seo.update({
        title: page > 1 ? `${name} (${page})` : name,
        description,
        path,
        keywords: [name, ...entry.node.children.map((child) => this.name(child))],
        jsonLd: [
          {
            '@type': 'CollectionPage',
            name,
            description,
            url: SITE_URL + localizePath(path, locale),
            inLanguage: locale,
          },
          breadcrumbJsonLd(
            [{ name: t.nav.home, path: '/' }, ...entry.path.map((node) => ({ name: this.name(node), path: `/category/${node.slug}` }))],
            locale,
          ),
        ],
      });
    });
  }

  protected name(node: CategoryNode): string {
    return pick(node.nameEn, node.nameRu, this.locale());
  }

  protected description(node: CategoryNode): string {
    return pick(node.descriptionEn, node.descriptionRu, this.locale());
  }

  protected visibleChildren(node: CategoryNode): CategoryNode[] {
    return node.children.filter((child) => child.articleCount > 0);
  }
}
