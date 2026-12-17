import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';
import { localeGuard } from './core/i18n/locale.guard';
import { Home } from './pages/home/home';
import { PublicLayout } from './pages/public-layout/public-layout';

// Public pages, mounted twice below: Russian at the root, English under /en (same scheme as
// pointcraftaws). All of them render inside PublicLayout (header + wiki sidebar + footer).
const publicPages: Routes = [
  {
    path: '',
    component: PublicLayout,
    children: [
      { path: '', component: Home },
      { path: 'category/:slug', loadComponent: () => import('./pages/category-page/category-page').then((m) => m.CategoryPage) },
      { path: 'articles/:slug', loadComponent: () => import('./pages/article-page/article-page').then((m) => m.ArticlePage) },
      { path: 'search', loadComponent: () => import('./pages/search-page/search-page').then((m) => m.SearchPage) },
      { path: '**', loadComponent: () => import('./pages/not-found/not-found').then((m) => m.NotFound) },
    ],
  },
];

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./pages/login/login').then((m) => m.Login) },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/dashboard/dashboard').then((m) => m.Dashboard),
    children: [
      { path: '', redirectTo: 'articles', pathMatch: 'full' },
      { path: 'articles', loadComponent: () => import('./pages/dashboard-articles/dashboard-articles').then((m) => m.DashboardArticles) },
      { path: 'articles/:id', loadComponent: () => import('./pages/dashboard-article-editor/dashboard-article-editor').then((m) => m.DashboardArticleEditor) },
      { path: 'categories', loadComponent: () => import('./pages/dashboard-categories/dashboard-categories').then((m) => m.DashboardCategories) },
    ],
  },
  { path: 'en', canActivate: [localeGuard('en')], children: publicPages },
  // Unknown URLs fall through to publicPages' '**' (NotFound, HTTP 404) in the matching locale.
  { path: '', canActivate: [localeGuard('ru')], children: publicPages },
];
