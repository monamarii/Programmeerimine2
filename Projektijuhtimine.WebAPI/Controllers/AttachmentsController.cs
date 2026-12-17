using MediatR;
using Projektijuhtimine.Application.Dto;
using Microsoft.AspNetCore.Mvc;
using Projektijuhtimine.Application.Features.Attachments;
namespace Projektijuhtimine.WebAPI.Controllers;
public class AttachmentsController : ApiControllerBase
{
    private readonly IMediator _mediator;
    public AttachmentsController(IMediator mediator) => _mediator = mediator;
    [HttpGet("get/{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        if (id <= 0) return NotFound();
        return Result(await _mediator.Send(new GetAttachmentQuery { Id = id }));
    }
    [HttpGet("list")]
    public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
        Result(await _mediator.Send(new ListAttachmentsQuery { Page = page, PageSize = pageSize }));

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromBody] AttachmentDto dto) =>
        Result(await _mediator.Send(new SaveAttachmentCommand { Dto = dto }));

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        Result(await _mediator.Send(new DeleteAttachmentCommand { Id = id }));
}
