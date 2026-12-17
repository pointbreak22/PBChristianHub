import { ChangeDetectionStrategy, Component, effect, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ArticleCard } from '../../components/article-card/article-card';
import { Icon } from '../../components/icon/icon';
import { SeoService } from '../../core/seo/seo.service';
import { ArticleSummary, CategoryNode } from '../../interfaces/content';
import { pick } from '../../shared/localized';
import { ContentService } from '../../services/content.service';
import { CategoryStore } from '../../stores/category.store';
import { LocaleStore } from '../../stores/locale.store';

@Component({
  selector: 'app-home',
  imports: [ArticleCard, Icon, RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Home {
  private readonly localeStore = inject(LocaleStore);
  private readonly seo = inject(SeoService);

  protected readonly t = this.localeStore.t;
  protected readonly locale = this.localeStore.locale;
  protected readonly prefix = this.localeStore.prefix;
  protected readonly categories = inject(CategoryStore).publicTree;
  protected readonly latest = signal<ArticleSummary[] | undefined>(undefined);

  constructor() {
    inject(ContentService).getArticles({ pageSize: 9 }).subscribe({
      next: (page) => this.latest.set(page.items),
      error: () => this.latest.set([]),
    });

    effect(() => {
      const t = this.t();
      this.seo.update({ title: t.seo.homeTitle, description: t.seo.homeDescription, path: '/' });
    });
  }

  protected name(node: CategoryNode): string {
    return pick(node.nameEn, node.nameRu, this.locale());
  }

  protected description(node: CategoryNode): string {
    return pick(node.descriptionEn, node.descriptionRu, this.locale());
  }
}
