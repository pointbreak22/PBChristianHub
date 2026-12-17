import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SiteFooter } from '../../components/site-footer/site-footer';
import { SiteHeader } from '../../components/site-header/site-header';
import { WikiSidebar } from '../../components/wiki-sidebar/wiki-sidebar';
import { CategoryStore } from '../../stores/category.store';

// Shell of every public page: SiteHeader on top, the wiki category tree on the left (a drawer
// on small screens), the routed page, SiteFooter.
@Component({
  selector: 'app-public-layout',
  imports: [RouterOutlet, SiteHeader, SiteFooter, WikiSidebar],
  templateUrl: './public-layout.html',
  styleUrl: './public-layout.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PublicLayout {
  protected readonly sidebarOpen = signal(false);

  constructor() {
    inject(CategoryStore).load();
  }
}
