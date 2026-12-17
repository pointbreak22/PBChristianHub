# CLAUDE.md

Bilingual (ru at `/`, en under `/en`) wiki-style blog about the owner's Bible research. Architecture
and visual style deliberately mirror the owner's other repo **pointbreak22/pointcraftaws** — when a
structural question has no obvious answer, check the equivalent file there first.

## Layout

- `Api/PBChristianApi` — .NET 10, 4 layers: `Domain` (entities, repository interfaces) ←
  `Application` (MediatR commands/queries per feature under `CQRS/<Feature>/{Commands,Queries,DTOs}`,
  `Common/` slug + exceptions) ← `Infrastructure` (EF Core SQLite, configurations, migrations,
  repositories) ← `WebAPI` (controllers, JWT, OpenAPI/Scalar, seeding). Application exceptions
  (`NotFound/Conflict/Validation`) → HTTP codes in `WebAPI/Middleware/ExceptionMappingMiddleware.cs`.
  Migrations: `dotnet ef migrations add <Name> -p Infrastructure -s WebAPI -o Migrations`; they apply on startup.
- `Client/pbchristian-client` — Angular 21 SSR, same conventions as pointcraftaws' client:
  `pages/` routed views, `components/` reusable pieces, `core/` (auth, http, i18n guard, seo),
  `services/` thin HTTP wrappers, `stores/` signal state, `shared/` pure helpers, `interfaces/` DTOs.
  3-file components, OnPush, signals, `input()`/`output()`, native control flow, Tailwind v4 tokens
  from `src/styles.css` (never hardcode colors; dark default + `[data-theme='light']`).

## Content model

- `Category` (self-referencing `ParentId`, any depth) and `Article` (Markdown body, `VideoUrl`,
  `Tags`, owned `Links` → table `ArticleLinks`, SEO overrides) — every text field exists as `…En` + `…Ru`.
  The API always returns both; the client picks by URL locale via `shared/localized.ts` (`pick` falls
  back to the other language).
- Every admin save of an existing article stores a full JSON snapshot of the previous state in
  `ArticleRevisions`; restore goes through `SaveArticleCommand`, so it's undoable too.
- Wiki links `[[slug]]` / `[[slug|text]]` and heading ids/TOC are produced by `shared/markdown.ts`,
  which escapes raw HTML and drops non-http(s) URLs — that's what makes `bypassSecurityTrustHtml`
  on the article body acceptable. Keep it that way if the renderer changes.
- Video embeds only for whitelisted hosts (`shared/video-embed.ts`).
- Videos: main `VideoUrl` (ru) + optional `VideoUrlEn` (shown on /en, each falls back to the other), plus
  owned `Videos` → table `ArticleVideos` ("Видео по теме"), each with `Language` "ru"/"en"/"" (both);
  the article page filters them by URL locale.

## SEO

Every public page calls `SeoService.update()` (title, description, canonical, hreflang ru/en/x-default,
OG/Twitter, one JSON-LD `@graph`). Unknown slugs set a real 404 via `RESPONSE_INIT`
(`core/http/not-found.ts`). `/sitemap.xml` is built by the API (`SeoController`) and proxied by
`src/server.ts`. In-page links must be `routerLink` + `fragment`, never bare `href="#…"` (base href).

## Domain

`pbchristianhub.com` is a placeholder — see DEPLOY.md §1 for every place to change.

## Diagrams

Article diagrams are generated, never hand-drawn: `python3 tools/diagrams/<script>.py` (shared look in
`tools/diagrams/style.py`, colors mirror the site tokens). Each writes `<name>.svg` (dark) and
`<name>.light.svg`; `shared/markdown.ts` emits both for `/images/articles/*.svg` and CSS shows the one
matching `[data-theme]`. Reference only the dark name in Markdown.
