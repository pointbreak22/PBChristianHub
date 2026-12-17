using Application.CQRS.Categories.Commands;
using Application.CQRS.Categories.DTOs;
using Application.CQRS.Categories.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/admin/categories")]
[Authorize]
public class AdminCategoriesController(ISender sender) : ApiControllerBase(sender)
{
    [HttpGet]
    public async Task<IActionResult> GetTree(CancellationToken cancellationToken)
        => Ok(await Sender.Send(new GetCategoryTreeQuery(), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SaveCategoryDto dto, CancellationToken cancellationToken)
        => Ok(new { id = await Sender.Send(new SaveCategoryCommand(null, dto), cancellationToken) });

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] SaveCategoryDto dto, CancellationToken cancellationToken)
        => Ok(new { id = await Sender.Send(new SaveCategoryCommand(id, dto), cancellationToken) });

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Sender.Send(new DeleteCategoryCommand(id), cancellationToken);
        return NoContent();
    }
}
