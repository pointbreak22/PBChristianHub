import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Icon } from '../../components/icon/icon';
import { CategoryNode } from '../../interfaces/content';
import { AdminService, apiErrorMessage } from '../../services/admin.service';

interface Row {
  node: CategoryNode;
  depth: number;
}

// /dashboard/categories — the category tree, with one shared form for create/edit.
@Component({
  selector: 'app-dashboard-categories',
  imports: [Icon, ReactiveFormsModule],
  templateUrl: './dashboard-categories.html',
  styleUrl: './dashboard-categories.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardCategories {
  private readonly admin = inject(AdminService);
  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly rows = signal<Row[]>([]);
  protected readonly editingId = signal<string | null | undefined>(undefined); // undefined = form closed, null = new
  protected readonly error = signal<string | null>(null);
  /** Icons offered for top-level categories (symbols in public/svg/icons.svg). */
  protected readonly icons = ['book', 'atom', 'code', 'scroll', 'leaf', 'terminal', 'chart', 'landmark', 'languages', 'sparkles', 'cross', 'layers', 'database'];

  protected readonly form = this.fb.group({
    parentId: this.fb.control(''),
    slug: this.fb.control(''),
    icon: this.fb.control('book'),
    nameRu: this.fb.control('', Validators.required),
    nameEn: this.fb.control('', Validators.required),
    descriptionRu: this.fb.control(''),
    descriptionEn: this.fb.control(''),
    sortOrder: this.fb.control(0),
  });

  constructor() {
    this.load();
  }

  create(parent?: CategoryNode): void {
    this.form.reset({ parentId: parent?.id ?? '', icon: 'book', sortOrder: 0 });
    this.editingId.set(null);
  }

  edit(node: CategoryNode): void {
    this.form.reset({
      parentId: node.parentId ?? '',
      slug: node.slug,
      icon: node.icon,
      nameRu: node.nameRu,
      nameEn: node.nameEn,
      descriptionRu: node.descriptionRu,
      descriptionEn: node.descriptionEn,
      sortOrder: node.sortOrder,
    });
    this.editingId.set(node.id);
  }

  cancel(): void {
    this.editingId.set(undefined);
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    this.admin
      .saveCategory(this.editingId() ?? null, { ...v, parentId: v.parentId || null, slug: v.slug || null })
      .subscribe({
        next: () => {
          this.editingId.set(undefined);
          this.load();
        },
        error: (e) => this.error.set(apiErrorMessage(e)),
      });
  }

  remove(node: CategoryNode): void {
    if (!confirm(`Удалить раздел «${node.nameRu}»?`)) return;
    this.admin.deleteCategory(node.id).subscribe({
      next: () => this.load(),
      error: (e) => this.error.set(apiErrorMessage(e)),
    });
  }

  private load(): void {
    this.error.set(null);
    this.admin.getCategories().subscribe({
      next: (tree) => {
        const rows: Row[] = [];
        const walk = (nodes: CategoryNode[], depth: number) =>
          nodes.forEach((node) => {
            rows.push({ node, depth });
            walk(node.children, depth + 1);
          });
        walk(tree, 0);
        this.rows.set(rows);
      },
      error: (e) => this.error.set(apiErrorMessage(e)),
    });
  }
}
