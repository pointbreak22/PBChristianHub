using Application.CQRS.Articles.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

/// <summary>Public, published articles only.</summary>
[Route("api/articles")]
[AllowAnonymous]
public class ArticlesController(ISender sender) : ApiControllerBase(sender)
{
    /// <param name="category">Category slug; includes all of its subcategories.</param>
    /// <param name="q">Search text (title, summary, body, tags — either language).</param>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? category, [FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await Sender.Send(new GetArticlesQuery(true, category, q, page, pageSize), cancellationToken));

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new GetArticleBySlugQuery(slug), cancellationToken));
}
