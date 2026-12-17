import { Injectable, computed, inject, signal } from '@angular/core';
import { CategoryNode } from '../interfaces/content';
import { ContentService } from '../services/content.service';

export interface FlatCategory {
  node: CategoryNode;
  depth: number;
  /** Root → … → this category. */
  path: CategoryNode[];
}

// The category tree feeds the sidebar on every public page, so it's loaded once per app
// (server and browser — the browser reuses the SSR response through hydration's HTTP cache).
@Injectable({ providedIn: 'root' })
export class CategoryStore {
  private readonly contentService = inject(ContentService);

  private readonly _tree = signal<CategoryNode[]>([]);
  private readonly _loaded = signal(false);
  private requested = false;

  readonly tree = this._tree.asReadonly();

  /** The tree without empty sections, for public pages: a category shows up once it has articles. */
  readonly publicTree = computed(() => {
    const prune = (nodes: CategoryNode[]): CategoryNode[] =>
      nodes.filter((node) => node.articleCount > 0).map((node) => ({ ...node, children: prune(node.children) }));
    return prune(this._tree());
  });

  /** Slug of an article → the category that holds it. */
  categoryOfArticle(slug: string): FlatCategory | undefined {
    return this.flat().find((item) => item.node.articles?.some((article) => article.slug === slug));
  }
  readonly loaded = this._loaded.asReadonly();

  /** Depth-first list with each node's ancestors, for lookups by slug and admin dropdowns. */
  readonly flat = computed(() => {
    const out: FlatCategory[] = [];
    const walk = (nodes: CategoryNode[], depth: number, path: CategoryNode[]) => {
      for (const node of nodes) {
        const nodePath = [...path, node];
        out.push({ node, depth, path: nodePath });
        walk(node.children, depth + 1, nodePath);
      }
    };
    walk(this._tree(), 0, []);
    return out;
  });

  load(force = false): void {
    if (this.requested && !force) return;
    this.requested = true;
    this.contentService.getCategories().subscribe({
      next: (tree) => {
        this._tree.set(tree);
        this._loaded.set(true);
      },
      error: () => this._loaded.set(true),
    });
  }

  bySlug(slug: string): FlatCategory | undefined {
    return this.flat().find((item) => item.node.slug === slug);
  }
}
