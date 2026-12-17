import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Icon } from '../../components/icon/icon';
import { ArticleSummary } from '../../interfaces/content';
import { AdminService, apiErrorMessage } from '../../services/admin.service';

@Component({
  selector: 'app-dashboard-articles',
  imports: [DatePipe, Icon, RouterLink],
  templateUrl: './dashboard-articles.html',
  styleUrl: './dashboard-articles.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardArticles {
  private readonly admin = inject(AdminService);

  protected readonly articles = signal<ArticleSummary[] | undefined>(undefined);
  protected readonly total = signal(0);
  protected readonly error = signal<string | null>(null);
  private query = '';

  constructor() {
    this.load();
  }

  search(event: Event, value: string): void {
    event.preventDefault();
    this.query = value.trim();
    this.load();
  }

  remove(article: ArticleSummary): void {
    if (!confirm(`Удалить статью «${article.titleRu || article.titleEn}» вместе с историей правок?`)) return;
    this.admin.deleteArticle(article.id).subscribe({
      next: () => this.load(),
      error: (e) => this.error.set(apiErrorMessage(e)),
    });
  }

  private load(): void {
    this.admin.listArticles({ q: this.query, pageSize: 100 }).subscribe({
      next: (page) => {
        this.articles.set(page.items);
        this.total.set(page.total);
      },
      error: (e) => this.error.set(apiErrorMessage(e)),
    });
  }
}
