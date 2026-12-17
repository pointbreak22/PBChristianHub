import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ArticleSummary } from '../../interfaces/content';
import { pick } from '../../shared/localized';
import { LocaleStore } from '../../stores/locale.store';
import { Icon } from '../icon/icon';

@Component({
  selector: 'app-article-card',
  imports: [DatePipe, Icon, RouterLink],
  templateUrl: './article-card.html',
  styleUrl: './article-card.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ArticleCard {
  private readonly localeStore = inject(LocaleStore);

  readonly article = input.required<ArticleSummary>();

  protected readonly prefix = this.localeStore.prefix;
  protected readonly locale = this.localeStore.locale;
  protected readonly title = computed(() => pick(this.article().titleEn, this.article().titleRu, this.locale()));
  protected readonly summary = computed(() => pick(this.article().summaryEn, this.article().summaryRu, this.locale()));
  protected readonly category = computed(() => {
    const c = this.article().category;
    return c ? { slug: c.slug, name: pick(c.nameEn, c.nameRu, this.locale()) } : null;
  });
}
