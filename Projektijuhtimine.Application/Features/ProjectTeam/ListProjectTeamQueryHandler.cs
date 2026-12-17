using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.ProjectTeam;

public class ListProjectTeamQueryHandler : IRequestHandler<ListProjectTeamQuery, OperationResult<PagedResult<ProjectTeamItemDto>>>
{
    private readonly ApplicationDbContext _db;

    public ListProjectTeamQueryHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<PagedResult<ProjectTeamItemDto>>> Handle(
        ListProjectTeamQuery request,
        CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100)
        {
            return new OperationResult<PagedResult<ProjectTeamItemDto>>()
                .AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        }

        // Guaranteed 0-result conditions -> return empty PagedResult immediately
        bool guaranteedEmpty =
            (request.ProjectId.HasValue && request.ProjectId.Value <= 0) ||
            (request.UserId.HasValue && request.UserId.Value <= 0) ||
            (request.ProjectStartFrom.HasValue && request.ProjectStartTo.HasValue && request.ProjectStartFrom > request.ProjectStartTo) ||
            (request.MinProjectBudget.HasValue && request.MaxProjectBudget.HasValue && request.MinProjectBudget > request.MaxProjectBudget) ||
            (request.MaxProjectBudget.HasValue && request.MaxProjectBudget.Value < 0);

        if (guaranteedEmpty)
        {
            var emptyResult = await _db.ProjectTeam
                .AsNoTracking()
                .Where(_ => false)
                .OrderBy(x => x.Id)
                .Select(x => new ProjectTeamItemDto
                {
                    Id = x.Id,
                    ProjectId = x.ProjectId,
                    UserId = x.UserId
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return new OperationResult<PagedResult<ProjectTeamItemDto>>(emptyResult);
        }

        var query = _db.ProjectTeam.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Filter))
        {
            var filter = request.Filter.Trim();
            query = query.Where(pm =>
                _db.Projects.Any(p => p.Id == pm.ProjectId && p.Name != null && p.Name.Contains(filter)) ||
                _db.Users.Any(u => u.Id == pm.UserId &&
                    ((u.Username != null && u.Username.Contains(filter)) ||
                     (u.Email != null && u.Email.Contains(filter)))));
        }

        if (request.ProjectId.HasValue)
            query = query.Where(pm => pm.ProjectId == request.ProjectId.Value);

        if (request.UserId.HasValue)
            query = query.Where(pm => pm.UserId == request.UserId.Value);

        if (request.ProjectStartFrom.HasValue)
        {
            query = query.Where(pm =>
                _db.Projects.Any(p => p.Id == pm.ProjectId && p.StartDate >= request.ProjectStartFrom.Value));
        }

        if (request.ProjectStartTo.HasValue)
        {
            query = query.Where(pm =>
                _db.Projects.Any(p => p.Id == pm.ProjectId && p.StartDate <= request.ProjectStartTo.Value));
        }

        if (request.MinProjectBudget.HasValue)
        {
            query = query.Where(pm =>
                _db.Projects.Any(p => p.Id == pm.ProjectId && p.Budget >= request.MinProjectBudget.Value));
        }

        if (request.MaxProjectBudget.HasValue)
        {
            query = query.Where(pm =>
                _db.Projects.Any(p => p.Id == pm.ProjectId && p.Budget <= request.MaxProjectBudget.Value));
        }

        if (request.IsProjectOverdue.HasValue)
        {
            query = request.IsProjectOverdue.Value
                ? query.Where(pm => _db.Projects.Any(p => p.Id == pm.ProjectId && p.Deadline < DateTime.UtcNow))
                : query.Where(pm => _db.Projects.Any(p => p.Id == pm.ProjectId && p.Deadline >= DateTime.UtcNow));
        }

        if (request.HasUserEmail.HasValue)
        {
            query = request.HasUserEmail.Value
                ? query.Where(pm => _db.Users.Any(u => u.Id == pm.UserId && !string.IsNullOrWhiteSpace(u.Email)))
                : query.Where(pm => _db.Users.Any(u => u.Id == pm.UserId && string.IsNullOrWhiteSpace(u.Email)));
        }

        var paged = await query
            .OrderBy(pm => pm.Id)
            .Select(pm => new ProjectTeamItemDto
            {
                Id = pm.Id,
                ProjectId = pm.ProjectId,
                UserId = pm.UserId
            })
            .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

        return new OperationResult<PagedResult<ProjectTeamItemDto>>(paged);
    }
}