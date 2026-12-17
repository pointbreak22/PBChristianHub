// Mirrors the API DTOs (Api/PBChristianApi/Application/CQRS/*/DTOs). Every text comes in both
// languages; components pick one with shared/localized.ts.

export interface CategoryNode {
  id: string;
  parentId: string | null;
  slug: string;
  icon: string;
  nameEn: string;
  nameRu: string;
  descriptionEn: string;
  descriptionRu: string;
  sortOrder: number;
  /** Published articles in this category and all its subcategories. */
  articleCount: number;
  children: CategoryNode[];
  /** Published articles directly in this category, oldest first (the sidebar tree's leaves). */
  articles: ArticleLeaf[];
}

export interface ArticleLeaf {
  slug: string;
  titleEn: string;
  titleRu: string;
}

export interface CategoryRef {
  slug: string;
  nameEn: string;
  nameRu: string;
}

export interface ArticleLink {
  url: string;
  titleEn: string | null;
  titleRu: string | null;
  noteEn: string | null;
  noteRu: string | null;
}

/** Another of the author's videos on the same topic (shown as "Видео по теме"). */
export interface ArticleVideo {
  url: string;
  titleEn: string | null;
  titleRu: string | null;
  /** 'ru' / 'en' = only on that language version of the site; '' or null = both. */
  language: string | null;
}

export interface ArticleSummary {
  id: string;
  slug: string;
  category: CategoryRef | null;
  titleEn: string;
  titleRu: string;
  summaryEn: string;
  summaryRu: string;
  coverImageUrl: string | null;
  hasVideo: boolean;
  tags: string[];
  isPublished: boolean;
  publishedAt: string | null;
  updatedAt: string;
}

export interface Paged<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

export interface ArticleDetails {
  id: string;
  slug: string;
  titleEn: string;
  titleRu: string;
  summaryEn: string;
  summaryRu: string;
  bodyEn: string;
  bodyRu: string;
  seoTitleEn: string;
  seoTitleRu: string;
  seoDescriptionEn: string;
  seoDescriptionRu: string;
  videoUrl: string | null;
  /** English-language version of the main video, shown on /en instead of videoUrl. */
  videoUrlEn: string | null;
  coverImageUrl: string | null;
  tags: string[];
  links: ArticleLink[];
  videos: ArticleVideo[];
  publishedAt: string | null;
  updatedAt: string;
  breadcrumbs: CategoryRef[];
  related: ArticleSummary[];
}
