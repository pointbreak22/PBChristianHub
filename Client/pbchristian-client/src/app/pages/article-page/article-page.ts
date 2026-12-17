import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, effect, inject, input, signal } from '@angular/core';
import { DomSanitizer, SafeHtml, SafeResourceUrl } from '@angular/platform-browser';
import { Router, RouterLink } from '@angular/router';
import { ArticleCard } from '../../components/article-card/article-card';
import { BreadcrumbItem, Breadcrumbs } from '../../components/breadcrumbs/breadcrumbs';
import { Icon } from '../../components/icon/icon';
import { injectNotFoundStatus } from '../../core/http/not-found';
import { SeoService } from '../../core/seo/seo.service';
import { AUTHOR_ID, SITE_LOGO, SITE_NAME, SITE_URL, WEBSITE_ID } from '../../core/seo/site';
import { breadcrumbJsonLd } from '../../core/seo/structured-data';
import { ArticleDetails, ArticleLink, ArticleVideo } from '../../interfaces/content';
import { localizePath } from '../../shared/locale-path';
import { hasTranslation, pick } from '../../shared/localized';
import { plainText, renderMarkdown } from '../../shared/markdown';
import { isVerticalVideo, toEmbedUrl, videoThumbnail } from '../../shared/video-embed';
import { ContentService } from '../../services/content.service';
import { LocaleStore } from '../../stores/locale.store';

interface RelatedVideo {
  url: string;
  title: string;
  embed: SafeResourceUrl | null;
  vertical: boolean;
}

// /articles/:slug (and /en/articles/:slug) — one wiki article: breadcrumbs, table of contents,
// embedded video, Markdown body with [[wiki links]], further-reading links, related articles.
@Component({
  selector: 'app-article-page',
  imports: [ArticleCard, Breadcrumbs, DatePipe, Icon, RouterLink],
  templateUrl: './article-page.html',
  styleUrl: './article-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ArticlePage {
  private readonly localeStore = inject(LocaleStore);
  private readonly contentService = inject(ContentService);
  private readonly seo = inject(SeoService);
  private readonly sanitizer = inject(DomSanitizer);
  private readonly router = inject(Router);
  private readonly setNotFound = injectNotFoundStatus();

  readonly slug = input.required<string>();

  protected readonly t = this.localeStore.t;
  protected readonly locale = this.localeStore.locale;
  protected readonly prefix = this.localeStore.prefix;
  protected readonly home = this.localeStore.home;

  /** undefined = loading, null = not found. */
  protected readonly article = signal<ArticleDetails | null | undefined>(undefined);

  protected readonly title = computed(() => this.text((a) => [a.titleEn, a.titleRu]));
  protected readonly summary = computed(() => this.text((a) => [a.summaryEn, a.summaryRu]));
  protected readonly translated = computed(() => {
    const a = this.article();
    return !a || hasTranslation(a.bodyEn || a.titleEn, a.bodyRu || a.titleRu, this.locale());
  });
  private readonly rendered = computed(() => renderMarkdown(this.text((a) => [a.bodyEn, a.bodyRu]), this.prefix()));
  protected readonly toc = computed(() => this.rendered().toc);
  /** Safe: renderMarkdown escapes raw HTML and drops non-http(s) URLs (see shared/markdown.ts). */
  protected readonly bodyHtml = computed<SafeHtml>(() => this.sanitizer.bypassSecurityTrustHtml(this.rendered().html));
  /** Main video in the page's language: videoUrlEn on /en, videoUrl on /, each falling back to the other. */
  protected readonly mainVideo = computed(() => {
    const a = this.article();
    return a ? (this.locale() === 'en' ? a.videoUrlEn || a.videoUrl : a.videoUrl || a.videoUrlEn) || null : null;
  });
  protected readonly videoEmbed = computed<SafeResourceUrl | null>(() => {
    const embed = toEmbedUrl(this.mainVideo());
    // Only URLs built by toEmbedUrl from whitelisted hosts reach the iframe.
    return embed ? this.sanitizer.bypassSecurityTrustResourceUrl(embed) : null;
  });
  protected readonly verticalVideo = computed(() => isVerticalVideo(this.mainVideo()));
  /** "Видео по теме": the same topic covered in more of the author's videos. */
  protected readonly moreVideos = computed<RelatedVideo[]>(() =>
    (this.article()?.videos ?? [])
      // Language-specific videos (e.g. from the English channel) only on that version of the site.
      .filter((video) => !video.language || video.language === this.locale())
      .map((video) => {
      const embed = toEmbedUrl(video.url);
      return {
        url: video.url,
        title: this.videoTitle(video),
        // Same rule as the main player: only whitelisted hosts reach an iframe.
        embed: embed ? this.sanitizer.bypassSecurityTrustResourceUrl(embed) : null,
        vertical: isVerticalVideo(video.url),
      };
    }),
  );
  protected readonly crumbs = computed<BreadcrumbItem[]>(() => {
    const a = this.article();
    if (!a) return [];
    return [
      { label: this.t().nav.home, link: this.home() },
      ...a.breadcrumbs.map((c) => ({ label: pick(c.nameEn, c.nameRu, this.locale()), link: `${this.prefix()}/category/${c.slug}` })),
      { label: this.title() },
    ];
  });

  constructor() {
    effect(() => {
      const slug = this.slug();
      this.article.set(undefined);
      this.contentService.getArticle(slug).subscribe({
        next: (article) => this.article.set(article),
        // Any failure renders the not-found state; a 404 from the API is the expected case.
        error: (_: HttpErrorResponse) => this.article.set(null),
      });
    });

    effect(() => this.updateSeo());
  }

  protected linkTitle(link: ArticleLink): string {
    return pick(link.titleEn, link.titleRu, this.locale()) || link.url;
  }

  protected videoTitle(video: ArticleVideo): string {
    return pick(video.titleEn, video.titleRu, this.locale());
  }

  protected linkNote(link: ArticleLink): string {
    return pick(link.noteEn, link.noteRu, this.locale());
  }

  /** Internal links in the rendered body (wiki links, /relative) navigate in-app instead of reloading. */
  protected onBodyClick(event: MouseEvent): void {
    const anchor = (event.target as HTMLElement | null)?.closest('a');
    if (!anchor || event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
    const href = anchor.getAttribute('href');
    if (!href) return;
    // Heading anchors: plain href="#x" would resolve against <base href="/"> and leave the page.
    if (href.startsWith('#')) {
      event.preventDefault();
      this.router.navigate([], { fragment: href.slice(1), queryParamsHandling: 'preserve' });
    } else if (anchor.dataset['internal'] === 'true') {
      event.preventDefault();
      this.router.navigateByUrl(href);
    }
  }

  private text(select: (a: ArticleDetails) => [string, string]): string {
    const a = this.article();
    if (!a) return '';
    const [en, ru] = select(a);
    return pick(en, ru, this.locale());
  }

  private updateSeo(): void {
    const a = this.article();
    const t = this.t();
    const locale = this.locale();
    if (a === undefined) return;
    const path = `/articles/${this.slug()}`;

    if (a === null) {
      this.setNotFound();
      this.seo.update({ title: t.seo.notFoundTitle, description: t.notFound.text, path, noindex: true });
      return;
    }

    const title = pick(a.seoTitleEn, a.seoTitleRu, locale) || this.title();
    const description =
      pick(a.seoDescriptionEn, a.seoDescriptionRu, locale) || this.summary() || plainText(this.text((x) => [x.bodyEn, x.bodyRu]));
    const url = SITE_URL + localizePath(path, locale);
    const image = a.coverImageUrl ?? videoThumbnail(this.mainVideo()) ?? undefined;
    const mainVideo = this.mainVideo();
    const embed = toEmbedUrl(mainVideo);

    const jsonLd: object[] = [
      {
        '@type': 'Article',
        '@id': `${url}#article`,
        headline: this.title(),
        description,
        url,
        mainEntityOfPage: url,
        inLanguage: locale,
        datePublished: a.publishedAt ?? a.updatedAt,
        dateModified: a.updatedAt,
        keywords: a.tags.join(', ') || undefined,
        articleSection: a.breadcrumbs.map((c) => pick(c.nameEn, c.nameRu, locale)),
        image: image ?? SITE_LOGO,
        author: { '@id': AUTHOR_ID },
        publisher: { '@type': 'Organization', name: SITE_NAME, logo: { '@type': 'ImageObject', url: SITE_LOGO } },
        isPartOf: { '@id': WEBSITE_ID },
        citation: a.links.map((link) => link.url),
      },
      breadcrumbJsonLd(
        [
          { name: t.nav.home, path: '/' },
          ...a.breadcrumbs.map((c) => ({ name: pick(c.nameEn, c.nameRu, locale), path: `/category/${c.slug}` })),
          { name: this.title() },
        ],
        locale,
      ),
    ];
    if (embed && mainVideo) {
      jsonLd.push({
        '@type': 'VideoObject',
        name: this.title(),
        description,
        embedUrl: embed,
        contentUrl: mainVideo,
        uploadDate: a.publishedAt ?? a.updatedAt,
        thumbnailUrl: videoThumbnail(mainVideo) ?? SITE_LOGO,
      });
    }

    for (const video of a.videos.filter((v) => !v.language || v.language === locale)) {
      const videoEmbed = toEmbedUrl(video.url);
      if (!videoEmbed) continue;
      jsonLd.push({
        '@type': 'VideoObject',
        name: this.videoTitle(video) || this.title(),
        description,
        embedUrl: videoEmbed,
        contentUrl: video.url,
        uploadDate: a.publishedAt ?? a.updatedAt,
        thumbnailUrl: videoThumbnail(video.url) ?? SITE_LOGO,
      });
    }

    this.seo.update({
      title,
      description,
      path,
      type: 'article',
      keywords: a.tags,
      image,
      publishedTime: a.publishedAt,
      modifiedTime: a.updatedAt,
      jsonLd,
    });
  }
}
