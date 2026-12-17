import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Icon } from '../icon/icon';

export interface BreadcrumbItem {
  label: string;
  /** routerLink target; omitted for the current page. */
  link?: string;
}

@Component({
  selector: 'app-breadcrumbs',
  imports: [Icon, RouterLink],
  template: `
    <nav aria-label="Breadcrumb" class="text-sm text-faint-foreground">
      <ol class="flex flex-wrap items-center gap-1">
        @for (item of items(); track $index; let last = $last) {
          <li class="flex items-center gap-1">
            @if (item.link && !last) {
              <a [routerLink]="item.link" class="rounded hover:text-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-500">{{ item.label }}</a>
              <svg appIcon="chevron-right" class="h-3.5 w-3.5"></svg>
            } @else {
              <span aria-current="page" class="text-muted-foreground">{{ item.label }}</span>
            }
          </li>
        }
      </ol>
    </nav>
  `,
  styleUrl: './breadcrumbs.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Breadcrumbs {
  readonly items = input.required<BreadcrumbItem[]>();
}
