using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.TimeLogs;

public class ListTimeLogsQuery : IRequest<OperationResult<PagedResult<TimeLogItemDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    // Fixed / text / foreign-key filters
    public string? Filter { get; set; }
    public int? TaskId { get; set; }
    public int? UserId { get; set; }
    public int? ProjectId { get; set; }

    // Range filters (log date and hours)
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public decimal? MinHours { get; set; }
    public decimal? MaxHours { get; set; }

    // Special / boolean state filters
    public bool? IsDescriptionEmpty { get; set; }
    public bool? IsTaskCompleted { get; set; }
}