import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GITHUB_URL, SITE_NAME } from '../../core/seo/site';
import { pick } from '../../shared/localized';
import { CategoryStore } from '../../stores/category.store';
import { LocaleStore } from '../../stores/locale.store';
import { Icon } from '../icon/icon';

@Component({
  selector: 'app-site-footer',
  imports: [Icon, RouterLink],
  templateUrl: './site-footer.html',
  styleUrl: './site-footer.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SiteFooter {
  private readonly localeStore = inject(LocaleStore);
  private readonly categoryStore = inject(CategoryStore);

  protected readonly t = this.localeStore.t;
  protected readonly home = this.localeStore.home;
  protected readonly prefix = this.localeStore.prefix;
  protected readonly siteName = SITE_NAME;
  protected readonly githubUrl = GITHUB_URL;
  protected readonly year = new Date().getUTCFullYear();

  protected readonly sections = computed(() =>
    this.categoryStore.tree().map((node) => ({ slug: node.slug, name: pick(node.nameEn, node.nameRu, this.localeStore.locale()) })),
  );
}
