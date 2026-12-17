import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, effect, inject, input, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormArray, NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { DomSanitizer } from '@angular/platform-browser';
import { Router, RouterLink } from '@angular/router';
import { startWith } from 'rxjs';
import { Icon } from '../../components/icon/icon';
import { ArticleEdit, ArticleRevision } from '../../interfaces/admin';
import { ArticleLink, ArticleVideo, CategoryNode } from '../../interfaces/content';
import { Locale } from '../../interfaces/locale';
import { renderMarkdown } from '../../shared/markdown';
import { toEmbedUrl } from '../../shared/video-embed';
import { AdminService, apiErrorMessage } from '../../services/admin.service';

interface CategoryOption {
  id: string;
  label: string;
}

/**
 * /dashboard/articles/new and /dashboard/articles/:id. Both languages are edited side by side via
 * tabs; the body is Markdown with a live preview. Saving an existing article stores its previous
 * state as a revision (listed on the right, restorable).
 */
@Component({
  selector: 'app-dashboard-article-editor',
  imports: [DatePipe, Icon, ReactiveFormsModule, RouterLink],
  templateUrl: './dashboard-article-editor.html',
  styleUrl: './dashboard-article-editor.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardArticleEditor {
  private readonly admin = inject(AdminService);
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly router = inject(Router);
  private readonly sanitizer = inject(DomSanitizer);

  /** Route param: an article id, or 'new'. */
  readonly id = input<string>('new');

  protected readonly isNew = computed(() => this.id() === 'new');
  protected readonly lang = signal<Locale>('ru');
  protected readonly preview = signal(false);
  protected readonly saving = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly savedAt = signal<Date | null>(null);
  protected readonly categories = signal<CategoryOption[]>([]);
  protected readonly revisions = signal<ArticleRevision[]>([]);
  protected readonly loaded = signal(false);

  protected readonly form = this.fb.group({
    categoryId: this.fb.control('', Validators.required),
    slug: this.fb.control(''),
    isPublished: this.fb.control(false),
    videoUrl: this.fb.control(''),
    videoUrlEn: this.fb.control(''),
    coverImageUrl: this.fb.control(''),
    tags: this.fb.control(''),
    titleRu: this.fb.control(''),
    titleEn: this.fb.control(''),
    summaryRu: this.fb.control(''),
    summaryEn: this.fb.control(''),
    bodyRu: this.fb.control(''),
    bodyEn: this.fb.control(''),
    seoTitleRu: this.fb.control(''),
    seoTitleEn: this.fb.control(''),
    seoDescriptionRu: this.fb.control(''),
    seoDescriptionEn: this.fb.control(''),
    revisionNote: this.fb.control(''),
    links: this.fb.array<ReturnType<DashboardArticleEditor['linkGroup']>>([]),
    videos: this.fb.array<ReturnType<DashboardArticleEditor['videoGroup']>>([]),
  });

  private readonly value = toSignal(this.form.valueChanges.pipe(startWith(this.form.getRawValue())), {
    initialValue: this.form.getRawValue(),
  });

  protected readonly previewHtml = computed(() => {
    const v = this.value();
    const body = (this.lang() === 'ru' ? v.bodyRu : v.bodyEn) ?? '';
    // Same renderer as the public page, so the preview is exact.
    return this.sanitizer.bypassSecurityTrustHtml(renderMarkdown(body, this.lang() === 'en' ? '/en' : '').html);
  });
  protected readonly videoRecognized = computed(() => {
    const url = this.value().videoUrl?.trim();
    return !url || toEmbedUrl(url) !== null;
  });
  protected readonly videoEnRecognized = computed(() => {
    const url = this.value().videoUrlEn?.trim();
    return !url || toEmbedUrl(url) !== null;
  });

  get links(): FormArray {
    return this.form.controls.links;
  }

  get videos(): FormArray {
    return this.form.controls.videos;
  }

  /** Per related video: is the URL from a host the public page can embed? */
  protected videoUrlRecognized(index: number): boolean {
    const url = (this.value().videos?.[index]?.url ?? '').trim();
    return !url || toEmbedUrl(url) !== null;
  }

  constructor() {
    this.admin.getCategories().subscribe((tree) => this.categories.set(flatten(tree)));

    effect(() => {
      const id = this.id();
      this.loaded.set(false);
      if (id === 'new') {
        this.form.reset();
        this.links.clear();
        this.videos.clear();
        this.loaded.set(true);
        return;
      }
      this.admin.getArticle(id).subscribe({
        next: (article) => {
          this.fill(article);
          this.loaded.set(true);
        },
        error: (e) => this.error.set(apiErrorMessage(e)),
      });
      this.loadRevisions(id);
    });
  }

  addLink(link?: ArticleLink): void {
    this.links.push(this.linkGroup(link));
  }

  removeLink(index: number): void {
    this.links.removeAt(index);
  }

  moveLink(index: number, delta: number): void {
    const target = index + delta;
    if (target < 0 || target >= this.links.length) return;
    const control = this.links.at(index);
    this.links.removeAt(index);
    this.links.insert(target, control);
  }

  addVideo(video?: ArticleVideo): void {
    this.videos.push(this.videoGroup(video));
  }

  removeVideo(index: number): void {
    this.videos.removeAt(index);
  }

  moveVideo(index: number, delta: number): void {
    const target = index + delta;
    if (target < 0 || target >= this.videos.length) return;
    const control = this.videos.at(index);
    this.videos.removeAt(index);
    this.videos.insert(target, control);
  }

  save(): void {
    if (this.form.invalid || this.saving()) {
      this.form.markAllAsTouched();
      this.error.set('Выберите раздел.');
      return;
    }
    const v = this.form.getRawValue();
    if (!v.titleRu.trim() && !v.titleEn.trim()) {
      this.error.set('Нужен заголовок хотя бы на одном языке.');
      return;
    }

    const payload: ArticleEdit = {
      id: this.isNew() ? null : this.id(),
      categoryId: v.categoryId,
      slug: v.slug || null,
      isPublished: v.isPublished,
      videoUrl: v.videoUrl || null,
      videoUrlEn: v.videoUrlEn || null,
      coverImageUrl: v.coverImageUrl || null,
      tags: v.tags.split(',').map((tag) => tag.trim()).filter(Boolean),
      titleRu: v.titleRu,
      titleEn: v.titleEn,
      summaryRu: v.summaryRu,
      summaryEn: v.summaryEn,
      bodyRu: v.bodyRu,
      bodyEn: v.bodyEn,
      seoTitleRu: v.seoTitleRu,
      seoTitleEn: v.seoTitleEn,
      seoDescriptionRu: v.seoDescriptionRu,
      seoDescriptionEn: v.seoDescriptionEn,
      revisionNote: v.revisionNote || null,
      links: v.links as ArticleLink[],
      videos: v.videos as ArticleVideo[],
    };

    this.saving.set(true);
    this.error.set(null);
    this.admin.saveArticle(payload).subscribe({
      next: (saved) => {
        this.saving.set(false);
        this.savedAt.set(new Date());
        this.form.controls.revisionNote.reset();
        if (this.isNew()) this.router.navigate(['/dashboard/articles', saved.id]);
        else {
          this.fill(saved);
          this.loadRevisions(saved.id!);
        }
      },
      error: (e) => {
        this.saving.set(false);
        this.error.set(apiErrorMessage(e));
      },
    });
  }

  restore(revision: ArticleRevision): void {
    if (!confirm(`Восстановить версию от ${new Date(revision.createdAt).toLocaleString()}? Текущая версия сохранится в истории.`)) return;
    this.admin.restoreRevision(this.id(), revision.id).subscribe({
      next: (article) => {
        this.fill(article);
        this.loadRevisions(this.id());
      },
      error: (e) => this.error.set(apiErrorMessage(e)),
    });
  }

  private loadRevisions(id: string): void {
    this.admin.getRevisions(id).subscribe((list) => this.revisions.set(list));
  }

  private fill(a: ArticleEdit): void {
    this.form.patchValue({
      categoryId: a.categoryId,
      slug: a.slug ?? '',
      isPublished: a.isPublished,
      videoUrl: a.videoUrl ?? '',
      videoUrlEn: a.videoUrlEn ?? '',
      coverImageUrl: a.coverImageUrl ?? '',
      tags: a.tags.join(', '),
      titleRu: a.titleRu,
      titleEn: a.titleEn,
      summaryRu: a.summaryRu,
      summaryEn: a.summaryEn,
      bodyRu: a.bodyRu,
      bodyEn: a.bodyEn,
      seoTitleRu: a.seoTitleRu,
      seoTitleEn: a.seoTitleEn,
      seoDescriptionRu: a.seoDescriptionRu,
      seoDescriptionEn: a.seoDescriptionEn,
    });
    this.links.clear();
    for (const link of a.links) this.addLink(link);
    this.videos.clear();
    for (const video of a.videos ?? []) this.addVideo(video);
  }

  private videoGroup(video?: ArticleVideo) {
    return this.fb.group({
      url: this.fb.control(video?.url ?? '', Validators.required),
      titleRu: this.fb.control(video?.titleRu ?? ''),
      titleEn: this.fb.control(video?.titleEn ?? ''),
      language: this.fb.control(video?.language ?? ''),
    });
  }

  private linkGroup(link?: ArticleLink) {
    return this.fb.group({
      url: this.fb.control(link?.url ?? '', Validators.required),
      titleRu: this.fb.control(link?.titleRu ?? ''),
      titleEn: this.fb.control(link?.titleEn ?? ''),
      noteRu: this.fb.control(link?.noteRu ?? ''),
      noteEn: this.fb.control(link?.noteEn ?? ''),
    });
  }
}

function flatten(nodes: CategoryNode[], depth = 0): CategoryOption[] {
  return nodes.flatMap((node) => [
    { id: node.id, label: `${'— '.repeat(depth)}${node.nameRu}` },
    ...flatten(node.children, depth + 1),
  ]);
}
