import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, input, linkedSignal, output } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink, RouterLinkActive } from '@angular/router';
import { filter, map } from 'rxjs';
import { Icon } from '../icon/icon';
import { ArticleLeaf, CategoryNode } from '../../interfaces/content';
import { pick } from '../../shared/localized';
import { stripLocale } from '../../shared/locale-path';
import { CategoryStore } from '../../stores/category.store';
import { LocaleStore } from '../../stores/locale.store';

/**
 * Wikipedia-style left navigation: the category tree, collapsible per branch. The branch holding
 * the current category starts expanded. On small screens it's a drawer toggled from SiteHeader.
 */
@Component({
  selector: 'app-wiki-sidebar',
  imports: [Icon, NgTemplateOutlet, RouterLink, RouterLinkActive],
  templateUrl: './wiki-sidebar.html',
  styleUrl: './wiki-sidebar.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WikiSidebar {
  private readonly categoryStore = inject(CategoryStore);
  private readonly localeStore = inject(LocaleStore);
  private readonly router = inject(Router);

  readonly open = input(false);
  /** Emitted when a link is followed, so the mobile drawer can close. */
  readonly navigated = output<void>();

  protected readonly t = this.localeStore.t;
  protected readonly locale = this.localeStore.locale;
  protected readonly prefix = this.localeStore.prefix;
  protected readonly home = this.localeStore.home;
  protected readonly tree = this.categoryStore.publicTree;

  private readonly url = toSignal(
    this.router.events.pipe(
      filter((event) => event instanceof NavigationEnd),
      map(() => this.router.url),
    ),
    { initialValue: this.router.url },
  );

  private readonly activeSlug = computed(() => stripLocale(this.url()).match(/^\/category\/([^/?#]+)/)?.[1] ?? null);
  private readonly activeArticle = computed(() => stripLocale(this.url()).match(/^\/articles\/([^/?#]+)/)?.[1] ?? null);

  /** Ids of expanded branches; reset whenever the route changes to the path of the open category or article. */
  protected readonly expanded = linkedSignal<Set<string>>(() => {
    const slug = this.activeSlug();
    const article = this.activeArticle();
    const active = slug ? this.categoryStore.bySlug(slug) : article ? this.categoryStore.categoryOfArticle(article) : undefined;
    return new Set(active?.path.map((node) => node.id) ?? []);
  });

  protected hasBranch(node: CategoryNode): boolean {
    return node.children.length > 0 || (node.articles?.length ?? 0) > 0;
  }

  protected articleTitle(article: ArticleLeaf): string {
    return pick(article.titleEn, article.titleRu, this.locale());
  }

  protected name(node: CategoryNode): string {
    return pick(node.nameEn, node.nameRu, this.locale());
  }

  protected toggle(node: CategoryNode): void {
    this.expanded.update((set) => {
      const next = new Set(set);
      if (next.has(node.id)) next.delete(node.id);
      else next.add(node.id);
      return next;
    });
  }
}
