using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Attachments;

public class ListAttachmentsQuery : IRequest<OperationResult<PagedResult<AttachmentItemDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    // Fixed / text / foreign-key filters
    public string? Filter { get; set; }
    public string? FileExtension { get; set; } // e.g., ".pdf", ".png"
    public int? TaskId { get; set; }
    public int? UserId { get; set; }

    // Range filters (upload date)
    public DateTime? UploadedFrom { get; set; }
    public DateTime? UploadedTo { get; set; }

    // Special / boolean state filters
    public bool? IsFilePathEmpty { get; set; }
    public bool? IsTaskCompleted { get; set; }
}