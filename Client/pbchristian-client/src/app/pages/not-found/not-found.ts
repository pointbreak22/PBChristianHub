import { ChangeDetectionStrategy, Component, effect, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { injectNotFoundStatus } from '../../core/http/not-found';
import { SeoService } from '../../core/seo/seo.service';
import { stripLocale } from '../../shared/locale-path';
import { LocaleStore } from '../../stores/locale.store';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink],
  template: `
    <div class="py-16 text-center">
      <p class="text-gradient text-6xl font-extrabold">404</p>
      <h1 class="mt-4 text-2xl font-bold text-foreground">{{ t().notFound.title }}</h1>
      <p class="mt-2 text-muted-foreground">{{ t().notFound.text }}</p>
      <a [routerLink]="home()" class="mt-6 inline-flex rounded-lg bg-accent-500 px-4 py-2 text-sm font-medium text-white hover:bg-accent-600">{{ t().notFound.back }}</a>
    </div>
  `,
  styleUrl: './not-found.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NotFound {
  private readonly localeStore = inject(LocaleStore);
  protected readonly t = this.localeStore.t;
  protected readonly home = this.localeStore.home;

  constructor() {
    injectNotFoundStatus()();
    const seo = inject(SeoService);
    const path = stripLocale(inject(Router).url);
    effect(() => seo.update({ title: this.t().seo.notFoundTitle, description: this.t().notFound.text, path, noindex: true }));
  }
}
