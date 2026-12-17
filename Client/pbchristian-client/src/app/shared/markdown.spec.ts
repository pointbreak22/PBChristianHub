import { renderMarkdown } from './markdown';

describe('renderMarkdown', () => {
  it('turns wiki links into locale-aware article links', () => {
    const { html } = renderMarkdown('See [[genesis-1|Genesis 1]] and [[exodus]].', '/en');
    expect(html).toContain('href="/en/articles/genesis-1"');
    expect(html).toContain('>Genesis 1</a>');
    expect(html).toContain('href="/en/articles/exodus"');
  });

  it('builds a table of contents with unique ids', () => {
    const { toc, html } = renderMarkdown('## Начало\n\ntext\n\n## Начало\n\n### Детали', '');
    expect(toc.map((x) => x.id)).toEqual(['начало', 'начало-2', 'детали']);
    expect(html).toContain('id="начало-2"');
  });

  it('escapes raw HTML and drops unsafe links', () => {
    const { html } = renderMarkdown('<script>alert(1)</script>\n\nText with [x](javascript:alert(1)) and <img src=x onerror=alert(1)>', '');
    expect(html).not.toContain('<script>');
    expect(html).not.toContain('<img');
    expect(html).not.toContain('href="javascript');
  });
});
