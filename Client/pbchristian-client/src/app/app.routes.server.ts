import { RenderMode, ServerRoute } from '@angular/ssr';

export const serverRoutes: ServerRoute[] = [
  // Auth-gated routes: the guard reads localStorage, which doesn't exist during SSR, so these
  // render client-side only.
  { path: 'dashboard/**', renderMode: RenderMode.Client },
  { path: 'login', renderMode: RenderMode.Client },
  // Everything public is rendered per request (not prerendered): articles come from the API, so
  // a build-time snapshot would go stale the moment an article is edited in the admin panel.
  { path: '**', renderMode: RenderMode.Server },
];
