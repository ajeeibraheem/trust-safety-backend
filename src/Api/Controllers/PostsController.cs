using Application.Commands;
using Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/posts")]
public class PostsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePost.Command cmd)
    {
        var id = await mediator.Send(cmd);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] string? cursor, [FromQuery] int limit = 20)
    {
        var result = await mediator.Send(new GetPostsPaged.Query(cursor, limit));
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var post = await mediator.Send(new GetPostById.Query(id));
        return post is null ? NotFound() : Ok(post);
    }
}
