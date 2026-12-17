import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ArticleDetails, ArticleSummary, CategoryNode, Paged } from '../interfaces/content';

export interface ArticleQuery {
  category?: string;
  q?: string;
  page?: number;
  pageSize?: number;
}

// Public endpoints — Api/PBChristianApi/WebAPI/Controllers/{Categories,Articles}Controller.cs.
@Injectable({ providedIn: 'root' })
export class ContentService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/api`;

  getCategories(): Observable<CategoryNode[]> {
    return this.http.get<CategoryNode[]>(`${this.base}/categories`);
  }

  getArticles(query: ArticleQuery): Observable<Paged<ArticleSummary>> {
    return this.http.get<Paged<ArticleSummary>>(`${this.base}/articles`, { params: toParams(query) });
  }

  getArticle(slug: string): Observable<ArticleDetails> {
    return this.http.get<ArticleDetails>(`${this.base}/articles/${encodeURIComponent(slug)}`);
  }
}

export function toParams(query: object): HttpParams {
  let params = new HttpParams();
  for (const [key, value] of Object.entries(query)) {
    if (value !== undefined && value !== null && value !== '') params = params.set(key, String(value));
  }
  return params;
}
