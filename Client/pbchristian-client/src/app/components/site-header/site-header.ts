import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink } from '@angular/router';
import { filter, map } from 'rxjs';
import { Icon } from '../icon/icon';
import { LOCALE_OPTIONS } from '../../shared/locale-options';
import { localizePath, stripLocale } from '../../shared/locale-path';
import { LocaleStore } from '../../stores/locale.store';
import { ThemeStore } from '../../stores/theme.store';

@Component({
  selector: 'app-site-header',
  imports: [Icon, RouterLink],
  templateUrl: './site-header.html',
  styleUrl: './site-header.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SiteHeader {
  private readonly themeStore = inject(ThemeStore);
  private readonly localeStore = inject(LocaleStore);
  private readonly router = inject(Router);

  /** Whether the mobile sidebar drawer is open (owned by PublicLayout). */
  readonly sidebarOpen = input(false);
  readonly toggleSidebar = output<void>();

  protected readonly theme = this.themeStore.theme;
  protected readonly locale = this.localeStore.locale;
  protected readonly t = this.localeStore.t;
  protected readonly home = this.localeStore.home;
  protected readonly prefix = this.localeStore.prefix;

  private readonly url = toSignal(
    this.router.events.pipe(
      filter((event) => event instanceof NavigationEnd),
      map(() => this.router.url),
    ),
    { initialValue: this.router.url },
  );

  // Each language option links to the same page in the other locale (query kept, e.g. ?q=).
  protected readonly localeLinks = computed(() => {
    const url = this.url();
    const path = stripLocale(url);
    const query = url.includes('?') ? url.slice(url.indexOf('?') + 1).split('#')[0] : '';
    const queryParams = Object.fromEntries(new URLSearchParams(query));
    return LOCALE_OPTIONS.map((option) => ({ ...option, href: localizePath(path, option.id), queryParams }));
  });

  toggleTheme(): void {
    this.themeStore.setTheme(this.theme() === 'dark' ? 'light' : 'dark');
  }

  search(event: Event, value: string): void {
    event.preventDefault();
    const q = value.trim();
    this.router.navigate([this.prefix() + '/search'], { queryParams: q ? { q } : {} });
  }
}
