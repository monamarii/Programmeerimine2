using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Projects;

public class ListProjectsQuery : IRequest<OperationResult<PagedResult<ProjectItemDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    // Fixed / text / exact filters
    public string? Filter { get; set; }
    public string? ExactName { get; set; }

    // Range filters (dates, budget, hourly rate)
    public DateTime? StartDateFrom { get; set; }
    public DateTime? StartDateTo { get; set; }
    public DateTime? DeadlineFrom { get; set; }
    public DateTime? DeadlineTo { get; set; }
    public decimal? MinBudget { get; set; }
    public decimal? MaxBudget { get; set; }
    public decimal? MinHourlyRate { get; set; }
    public decimal? MaxHourlyRate { get; set; }

    // Special / boolean state filters
    public bool? IsOverdue { get; set; }
    public bool? HasMembers { get; set; }
    public bool? IsEmpty { get; set; } // No tasks in the project
}