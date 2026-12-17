import { DOCUMENT } from '@angular/common';
import { Injectable, inject } from '@angular/core';
import { Meta, Title } from '@angular/platform-browser';
import { Locale } from '../../interfaces/locale';
import { localizePath } from '../../shared/locale-path';
import { LocaleStore } from '../../stores/locale.store';
import { AUTHOR_ID, GITHUB_URL, OG_IMAGE, SITE_LOGO, SITE_NAME, SITE_URL, WEBSITE_ID } from './site';

export interface SeoData {
  title: string;
  description: string;
  /** Locale-independent path of the page, e.g. '/' or '/articles/welcome'. */
  path: string;
  type?: 'website' | 'article';
  keywords?: string[];
  /** Page-specific schema.org nodes, merged into one @graph with the website node. */
  jsonLd?: object[];
  noindex?: boolean;
  /** Page-specific link-preview picture (absolute URL). */
  image?: string;
  /** For articles: ISO dates for article:published_time / modified_time. */
  publishedTime?: string | null;
  modifiedTime?: string | null;
}

const OG_LOCALE: Record<Locale, string> = { ru: 'ru_RU', en: 'en_US' };
const LOCALES: Locale[] = ['ru', 'en'];

// Per-page <head>: title, description, canonical, hreflang alternates, Open Graph/Twitter and a
// single JSON-LD @graph. Works the same under SSR and in the browser — it only touches the
// document through DOCUMENT/Meta/Title, and replaces its own elements instead of appending.
// (Same design as pointcraftaws' SeoService.)
@Injectable({ providedIn: 'root' })
export class SeoService {
  private readonly document = inject(DOCUMENT);
  private readonly title = inject(Title);
  private readonly meta = inject(Meta);
  private readonly localeStore = inject(LocaleStore);

  update(data: SeoData): void {
    const locale = this.localeStore.locale();
    const url = SITE_URL + localizePath(data.path, locale);
    const image = data.image ? absolute(data.image) : OG_IMAGE[locale];
    const fullTitle = data.path === '/' ? data.title : `${data.title} — ${SITE_NAME}`;

    this.title.setTitle(fullTitle);
    this.meta.updateTag({ name: 'description', content: data.description });
    this.meta.updateTag({ name: 'robots', content: data.noindex ? 'noindex, follow' : 'index, follow, max-image-preview:large' });
    if (data.keywords?.length) this.meta.updateTag({ name: 'keywords', content: data.keywords.join(', ') });
    else this.meta.removeTag('name="keywords"');

    this.meta.updateTag({ property: 'og:type', content: data.type ?? 'website' });
    this.meta.updateTag({ property: 'og:site_name', content: SITE_NAME });
    this.meta.updateTag({ property: 'og:url', content: url });
    this.meta.updateTag({ property: 'og:title', content: data.title });
    this.meta.updateTag({ property: 'og:description', content: data.description });
    this.meta.updateTag({ property: 'og:image', content: image });
    this.meta.updateTag({ property: 'og:locale', content: OG_LOCALE[locale] });
    this.meta.updateTag({ property: 'og:locale:alternate', content: OG_LOCALE[locale === 'ru' ? 'en' : 'ru'] });
    this.setOrRemove('article:published_time', data.type === 'article' ? data.publishedTime : null);
    this.setOrRemove('article:modified_time', data.type === 'article' ? data.modifiedTime : null);
    this.meta.updateTag({ name: 'twitter:card', content: 'summary_large_image' });
    this.meta.updateTag({ name: 'twitter:title', content: data.title });
    this.meta.updateTag({ name: 'twitter:description', content: data.description });
    this.meta.updateTag({ name: 'twitter:image', content: image });

    this.setLink('canonical', null, data.noindex ? null : url);
    for (const alternate of LOCALES) {
      this.setLink('alternate', alternate, data.noindex ? null : SITE_URL + localizePath(data.path, alternate));
    }
    this.setLink('alternate', 'x-default', data.noindex ? null : SITE_URL + localizePath(data.path, 'ru'));

    this.setJsonLd({
      '@context': 'https://schema.org',
      '@graph': [...this.siteNodes(locale), ...(data.jsonLd ?? [])],
    });
  }

  private siteNodes(locale: Locale): object[] {
    return [
      {
        '@type': 'WebSite',
        '@id': WEBSITE_ID,
        name: SITE_NAME,
        url: SITE_URL + localizePath('/', locale),
        inLanguage: locale,
        description: this.localeStore.t().seo.siteDescription,
        publisher: { '@id': AUTHOR_ID },
        // Lets search engines show a search box for the site (Sitelinks Searchbox).
        potentialAction: {
          '@type': 'SearchAction',
          target: `${SITE_URL}${localizePath('/search', locale)}?q={search_term_string}`,
          'query-input': 'required name=search_term_string',
        },
      },
      {
        '@type': 'Person',
        '@id': AUTHOR_ID,
        name: 'pointbreak22',
        url: SITE_URL,
        image: SITE_LOGO,
        sameAs: [GITHUB_URL],
      },
    ];
  }

  private setOrRemove(property: string, content: string | null | undefined): void {
    if (content) this.meta.updateTag({ property, content });
    else this.meta.removeTag(`property="${property}"`);
  }

  /** Adds, updates or (with href null) removes one <link> owned by this service. */
  private setLink(rel: string, hreflang: string | null, href: string | null): void {
    const selector = hreflang ? `link[rel="${rel}"][hreflang="${hreflang}"]` : `link[rel="${rel}"]:not([hreflang])`;
    let link = this.document.head.querySelector<HTMLLinkElement>(selector);
    if (!href) {
      link?.remove();
      return;
    }
    if (!link) {
      link = this.document.createElement('link');
      link.setAttribute('rel', rel);
      if (hreflang) link.setAttribute('hreflang', hreflang);
      this.document.head.appendChild(link);
    }
    link.setAttribute('href', href);
  }

  private setJsonLd(graph: object): void {
    let script = this.document.head.querySelector<HTMLScriptElement>('script#seo-jsonld');
    if (!script) {
      script = this.document.createElement('script');
      script.id = 'seo-jsonld';
      script.type = 'application/ld+json';
      this.document.head.appendChild(script);
    }
    // '<' escaped so no string in the content can close the <script> element early.
    script.textContent = JSON.stringify(graph).replace(/</g, '\\u003c');
  }
}

function absolute(url: string): string {
  return /^https?:\/\//i.test(url) ? url : SITE_URL + (url.startsWith('/') ? url : '/' + url);
}
