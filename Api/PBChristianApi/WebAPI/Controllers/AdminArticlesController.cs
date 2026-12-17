using Application.CQRS.Articles.Commands;
using Application.CQRS.Articles.DTOs;
using Application.CQRS.Articles.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/admin/articles")]
[Authorize]
public class AdminArticlesController(ISender sender) : ApiControllerBase(sender)
{
    /// <summary>All articles, drafts included.</summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? category, [FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
        => Ok(await Sender.Send(new GetArticlesQuery(false, category, q, page, pageSize), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new GetArticleForEditQuery(id), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ArticleEditDto dto, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new SaveArticleCommand(null, dto), cancellationToken));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ArticleEditDto dto, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new SaveArticleCommand(id, dto), cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Sender.Send(new DeleteArticleCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/revisions")]
    public async Task<IActionResult> Revisions(Guid id, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new GetArticleRevisionsQuery(id), cancellationToken));

    [HttpGet("{id:guid}/revisions/{revisionId:guid}")]
    public async Task<IActionResult> Revision(Guid id, Guid revisionId, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new GetArticleRevisionQuery(id, revisionId), cancellationToken));

    [HttpPost("{id:guid}/revisions/{revisionId:guid}/restore")]
    public async Task<IActionResult> Restore(Guid id, Guid revisionId, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new RestoreArticleRevisionCommand(id, revisionId), cancellationToken));
}
