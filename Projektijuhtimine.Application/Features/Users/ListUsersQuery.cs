using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Users;

public class ListUsersQuery : IRequest<OperationResult<PagedResult<UserItemDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    // Fixed / text / exact filters
    public string? Filter { get; set; }
    public string? EmailDomain { get; set; } // e.g., "gmail.com" or "@example.ee"

    // Range filters (user ID bounds or task count bounds)
    public int? MinUserId { get; set; }
    public int? MaxUserId { get; set; }
    public int? MinAssignedTasks { get; set; }
    public int? MaxAssignedTasks { get; set; }

    // Special / boolean state filters
    public bool? HasEmail { get; set; }
    public bool? IsProjectMember { get; set; }
    public bool? HasOpenTasks { get; set; }
}