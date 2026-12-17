using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.ProjectTeam;

public class ListProjectTeamQuery : IRequest<OperationResult<PagedResult<ProjectTeamItemDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    // Fixed / text / foreign-key filters
    public string? Filter { get; set; }
    public int? ProjectId { get; set; }
    public int? UserId { get; set; }

    // Range filters (project timeline / budget bounds)
    public DateTime? ProjectStartFrom { get; set; }
    public DateTime? ProjectStartTo { get; set; }
    public decimal? MinProjectBudget { get; set; }
    public decimal? MaxProjectBudget { get; set; }

    // Special / boolean state filters
    public bool? IsProjectOverdue { get; set; }
    public bool? HasUserEmail { get; set; }
}