# PBChristian Hub

Двуязычный (RU/EN) вики-блог об исследованиях Библии: разделы и подразделы, статьи с видео и
ссылками на доп. материалы, история правок, админка и SEO. Архитектура и визуальный стиль
повторяют [pointcraftaws](https://github.com/pointbreak22/pointcraftaws).

## Стек

| Часть | Технологии |
|---|---|
| `Client/pbchristian-client` | Angular 21 (standalone, signals) + SSR (Express), Tailwind CSS v4, `marked` для Markdown |
| `Api/PBChristianApi` | .NET 10, Clean Architecture (Domain / Application / Infrastructure / WebAPI), MediatR (CQRS), EF Core + SQLite, JWT |
| Инфраструктура | Docker Compose (api + client + Caddy с автоматическим HTTPS), GitHub Actions → GHCR → VM по SSH |

## Что уже есть в каркасе

- **Двуязычие.** Русский по адресу `/…`, английский — `/en/…`. Все тексты статей и разделов хранятся
  в БД в двух вариантах (`…Ru` / `…En`). Если перевода ещё нет, показывается другой язык с пометкой.
- **Разделы и подразделы** любой глубины (например «Библия и наука → Космология»), дерево в боковом
  меню, страница раздела показывает статьи раздела и всех его подразделов.
- **Статьи как в вики:** Markdown, ссылки на другие статьи `[[slug]]` / `[[slug|текст]]`, автоматическое
  оглавление, хлебные крошки, «статьи по теме», теги, поиск по обоим языкам.
- **Видео:** у статьи есть поле ссылки на видео (YouTube, Vimeo, Rutube) — встраивается плеером.
- **Дополнительные материалы:** список ссылок у статьи (URL, название и пояснение на двух языках) —
  отдельная таблица `ArticleLinks` в БД.
- **История правок:** каждое сохранение в админке сохраняет предыдущую версию статьи (`ArticleRevisions`),
  любую можно восстановить.
- **Админка** (`/login` → `/dashboard`): список статей, редактор с вкладками RU/EN и предпросмотром,
  ссылки, SEO-поля, публикация/черновик; управление деревом разделов.
- **SEO:** серверный рендеринг, `title`/`description`/canonical, `hreflang` (ru, en, x-default),
  Open Graph/Twitter, JSON-LD (`WebSite` + `SearchAction`, `Article`, `VideoObject`, `BreadcrumbList`,
  `CollectionPage`), настоящий HTTP 404, `sitemap.xml` из БД с языковыми альтернативами, `robots.txt`.

## Локальный запуск

```bash
# API (http://localhost:5222, документация API — /scalar/v1)
cd Api/PBChristianApi/WebAPI
dotnet user-secrets init
dotnet user-secrets set "Jwt:SigningKey" "<любая длинная строка, 32+ символа>"
dotnet user-secrets set "Admin:Username" "admin"
dotnet user-secrets set "Admin:PasswordHash" "<хэш, см. DEPLOY.md → Admin login>"
dotnet run --launch-profile http

# Клиент (http://localhost:4200)
cd Client/pbchristian-client
npm install
npx ng serve
```

База SQLite создаётся и мигрируется при старте API; в пустую базу добавляются стартовые разделы и
одна пробная статья (`WebAPI/SeedData/ContentSeeder.cs`) — их можно править и удалять в админке.

Деплой — см. [DEPLOY.md](DEPLOY.md).
