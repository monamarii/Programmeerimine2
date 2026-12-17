using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Tasks;

public class ListTasksQuery : IRequest<OperationResult<PagedResult<TaskItemDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    // Fixed / text / foreign-key filters
    public string? Filter { get; set; }
    public int? ProjectId { get; set; }
    public int? ResponsibleUserId { get; set; }

    // Range filters (dates, estimated hours, fixed price)
    public DateTime? StartDateFrom { get; set; }
    public DateTime? StartDateTo { get; set; }
    public decimal? MinEstimatedHours { get; set; }
    public decimal? MaxEstimatedHours { get; set; }
    public decimal? MinFixedPrice { get; set; }
    public decimal? MaxFixedPrice { get; set; }

    // Special / boolean state filters
    public bool? IsCompleted { get; set; }
    public bool? IsDescriptionEmpty { get; set; }
}