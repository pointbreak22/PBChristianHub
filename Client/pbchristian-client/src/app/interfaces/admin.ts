import { ArticleLink, ArticleVideo } from './content';

export interface ArticleEdit {
  id: string | null;
  categoryId: string;
  slug: string | null;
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
  videoUrlEn: string | null;
  coverImageUrl: string | null;
  tags: string[];
  links: ArticleLink[];
  videos: ArticleVideo[];
  isPublished: boolean;
  revisionNote?: string | null;
  createdAt?: string | null;
  updatedAt?: string | null;
  publishedAt?: string | null;
}

export interface ArticleRevision {
  id: string;
  createdAt: string;
  note: string;
  titleEn: string;
  titleRu: string;
}

export interface ArticleRevisionDetails {
  id: string;
  createdAt: string;
  note: string;
  article: ArticleEdit;
}

export interface SaveCategory {
  parentId: string | null;
  slug: string | null;
  icon: string;
  nameEn: string;
  nameRu: string;
  descriptionEn: string;
  descriptionRu: string;
  sortOrder: number;
}
