using Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Uploads;

[ApiController]
[Route("api/uploads")] // simple TUS-like resumable protocol
public class ResumableUploadsController(IMediator mediator, ResumableStore store) : ControllerBase
{
    [HttpPost]
    public IActionResult Start([FromQuery] long length)
    {
        var id = store.Start(length);
        return Accepted(new { uploadId = id });
    }

    [HttpPatch("{uploadId}")]
    public async Task<IActionResult> Patch(Guid uploadId)
    {
        using var ms = new MemoryStream();
        await Request.Body.CopyToAsync(ms);
        var bytes = ms.ToArray();
        var offset = store.Append(uploadId, bytes);
        return Ok(new { offset });
    }

    [HttpPost("{uploadId}/complete")]
    public async Task<IActionResult> Complete(Guid uploadId, [FromQuery] Guid accountId, [FromQuery] string caption)
    {
        var filePath = store.Complete(uploadId);
        var id = await mediator.Send(new CompleteUpload.Command(accountId, caption, filePath));
        return Created($"/api/posts/{id}", new { id });
    }
}
