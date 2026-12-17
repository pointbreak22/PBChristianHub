import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ArticleEdit, ArticleRevision, ArticleRevisionDetails, SaveCategory } from '../interfaces/admin';
import { ArticleSummary, CategoryNode, Paged } from '../interfaces/content';
import { ArticleQuery, toParams } from './content.service';

// Admin endpoints (JWT via authInterceptor) — Api/PBChristianApi/WebAPI/Controllers/Admin*Controller.cs.
@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/api/admin`;

  listArticles(query: ArticleQuery): Observable<Paged<ArticleSummary>> {
    return this.http.get<Paged<ArticleSummary>>(`${this.base}/articles`, { params: toParams(query) });
  }

  getArticle(id: string): Observable<ArticleEdit> {
    return this.http.get<ArticleEdit>(`${this.base}/articles/${id}`);
  }

  saveArticle(article: ArticleEdit): Observable<ArticleEdit> {
    return article.id
      ? this.http.put<ArticleEdit>(`${this.base}/articles/${article.id}`, article)
      : this.http.post<ArticleEdit>(`${this.base}/articles`, article);
  }

  deleteArticle(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/articles/${id}`);
  }

  getRevisions(id: string): Observable<ArticleRevision[]> {
    return this.http.get<ArticleRevision[]>(`${this.base}/articles/${id}/revisions`);
  }

  getRevision(id: string, revisionId: string): Observable<ArticleRevisionDetails> {
    return this.http.get<ArticleRevisionDetails>(`${this.base}/articles/${id}/revisions/${revisionId}`);
  }

  restoreRevision(id: string, revisionId: string): Observable<ArticleEdit> {
    return this.http.post<ArticleEdit>(`${this.base}/articles/${id}/revisions/${revisionId}/restore`, {});
  }

  getCategories(): Observable<CategoryNode[]> {
    return this.http.get<CategoryNode[]>(`${this.base}/categories`);
  }

  saveCategory(id: string | null, category: SaveCategory): Observable<{ id: string }> {
    return id
      ? this.http.put<{ id: string }>(`${this.base}/categories/${id}`, category)
      : this.http.post<{ id: string }>(`${this.base}/categories`, category);
  }

  deleteCategory(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/categories/${id}`);
  }
}

/** The API answers 400/404/409 with { message }; anything else gets a generic text. */
export function apiErrorMessage(error: unknown): string {
  const body = (error as { error?: { message?: string } | string })?.error;
  if (typeof body === 'string' && body) return body;
  if (body && typeof body === 'object' && body.message) return body.message;
  return 'Request failed.';
}
