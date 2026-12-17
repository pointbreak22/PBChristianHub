import { Marked, Tokens } from 'marked';

export interface TocEntry {
  id: string;
  text: string;
  level: number;
}

export interface RenderedMarkdown {
  html: string;
  toc: TocEntry[];
}

const SAFE_URL = /^(https?:|mailto:|\/|#)/i;

function escapeHtml(text: string): string {
  return text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
}

function headingId(text: string, used: Set<string>): string {
  const base =
    text
      .toLowerCase()
      .replace(/<[^>]+>/g, '')
      .replace(/[^\p{L}\p{N}]+/gu, '-')
      .replace(/^-+|-+$/g, '') || 'section';
  let id = base;
  for (let i = 2; used.has(id); i++) id = `${base}-${i}`;
  used.add(id);
  return id;
}

/**
 * Article Markdown → HTML plus a table of contents.
 *
 * - `[[slug]]` / `[[slug|text]]` become wiki links to `/articles/slug` in the current locale
 *   (`articlePrefix` is '' or '/en'); the article page turns their clicks into router navigation.
 * - h2/h3 get ids for the table of contents and anchor links.
 * - Raw HTML in the source is escaped and only http(s)/mailto/relative URLs are kept, so the
 *   result is safe to bind with bypassSecurityTrustHtml (needed to keep the heading ids, which
 *   Angular's sanitizer would strip).
 */
export function renderMarkdown(source: string, articlePrefix: string): RenderedMarkdown {
  const toc: TocEntry[] = [];
  const used = new Set<string>();
  const marked = new Marked({ gfm: true, breaks: false });

  marked.use({
    extensions: [
      {
        name: 'wikiLink',
        level: 'inline',
        start: (src: string) => src.indexOf('[['),
        tokenizer(src: string) {
          const match = /^\[\[([a-z0-9-]+)(?:\|([^\]]+))?\]\]/.exec(src);
          if (!match) return undefined;
          return { type: 'wikiLink', raw: match[0], slug: match[1], text: match[2] ?? match[1] };
        },
        renderer(token) {
          const href = `${articlePrefix}/articles/${token['slug']}`;
          return `<a href="${href}" class="wiki-link" data-internal="true">${escapeHtml(token['text'])}</a>`;
        },
      },
    ],
    renderer: {
      html(token: Tokens.HTML | Tokens.Tag) {
        return escapeHtml(token.text);
      },
      heading(token: Tokens.Heading) {
        const text = this.parser.parseInline(token.tokens);
        const level = Math.min(Math.max(token.depth, 2), 4);
        const id = headingId(token.text, used);
        if (level <= 3) toc.push({ id, text: text.replace(/<[^>]+>/g, ''), level });
        return `<h${level} id="${id}"><a href="#${id}" class="heading-anchor" aria-hidden="true">#</a>${text}</h${level}>\n`;
      },
      link(token: Tokens.Link) {
        const text = this.parser.parseInline(token.tokens);
        if (!SAFE_URL.test(token.href)) return text;
        const external = /^https?:/i.test(token.href);
        const title = token.title ? ` title="${escapeHtml(token.title)}"` : '';
        return external
          ? `<a href="${escapeHtml(token.href)}"${title} target="_blank" rel="noopener">${text}</a>`
          : `<a href="${escapeHtml(token.href)}"${title} data-internal="true">${text}</a>`;
      },
      image(token: Tokens.Image) {
        if (!SAFE_URL.test(token.href)) return escapeHtml(token.text);
        return `<img src="${escapeHtml(token.href)}" alt="${escapeHtml(token.text)}" loading="lazy" decoding="async" />`;
      },
    },
  });

  const html = marked.parse(source ?? '', { async: false });
  return { html, toc };
}

/** Plain-text excerpt (for meta descriptions when the summary is empty). */
export function plainText(source: string, maxLength = 160): string {
  const text = (source ?? '')
    .replace(/\[\[[a-z0-9-]+\|([^\]]+)\]\]/g, '$1')
    .replace(/\[\[([a-z0-9-]+)\]\]/g, '$1')
    .replace(/[#>*_`~\-[\]()!]/g, ' ')
    .replace(/\s+/g, ' ')
    .trim();
  return text.length > maxLength ? text.slice(0, maxLength - 1).trimEnd() + '…' : text;
}
