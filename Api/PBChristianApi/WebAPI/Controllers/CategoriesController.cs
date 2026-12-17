using Application.CQRS.Categories.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

/// <summary>Public: the category tree for the sidebar and category pages.</summary>
[Route("api/categories")]
[AllowAnonymous]
public class CategoriesController(ISender sender) : ApiControllerBase(sender)
{
    [HttpGet]
    public async Task<IActionResult> GetTree(CancellationToken cancellationToken)
        => Ok(await Sender.Send(new GetCategoryTreeQuery(), cancellationToken));
}
