using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Projects;

public class ListProjectsQueryHandler : IRequestHandler<ListProjectsQuery, OperationResult<PagedResult<ProjectItemDto>>>
{
    private readonly ApplicationDbContext _db;

    public ListProjectsQueryHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<PagedResult<ProjectItemDto>>> Handle(
        ListProjectsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100)
        {
            return new OperationResult<PagedResult<ProjectItemDto>>()
                .AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        }

        // Guaranteed 0-result conditions -> return empty PagedResult immediately
        bool guaranteedEmpty =
            (request.StartDateFrom.HasValue && request.StartDateTo.HasValue && request.StartDateFrom > request.StartDateTo) ||
            (request.DeadlineFrom.HasValue && request.DeadlineTo.HasValue && request.DeadlineFrom > request.DeadlineTo) ||
            (request.MinBudget.HasValue && request.MaxBudget.HasValue && request.MinBudget > request.MaxBudget) ||
            (request.MinHourlyRate.HasValue && request.MaxHourlyRate.HasValue && request.MinHourlyRate > request.MaxHourlyRate) ||
            (request.MaxBudget.HasValue && request.MaxBudget.Value < 0) ||
            (request.MaxHourlyRate.HasValue && request.MaxHourlyRate.Value < 0);

        if (guaranteedEmpty)
        {
            var emptyResult = await _db.Projects
                .AsNoTracking()
                .Where(_ => false)
                .OrderBy(x => x.Id)
                .Select(x => new ProjectItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    StartDate = x.StartDate,
                    Deadline = x.Deadline,
                    Budget = x.Budget,
                    HourlyRate = x.HourlyRate
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return new OperationResult<PagedResult<ProjectItemDto>>(emptyResult);
        }

        var query = _db.Projects.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Filter))
        {
            var filter = request.Filter.Trim();
            query = query.Where(x => x.Name != null && x.Name.Contains(filter));
        }

        if (!string.IsNullOrWhiteSpace(request.ExactName))
        {
            var exactName = request.ExactName.Trim();
            query = query.Where(x => x.Name == exactName);
        }

        if (request.StartDateFrom.HasValue)
            query = query.Where(x => x.StartDate >= request.StartDateFrom.Value);

        if (request.StartDateTo.HasValue)
            query = query.Where(x => x.StartDate <= request.StartDateTo.Value);

        if (request.DeadlineFrom.HasValue)
            query = query.Where(x => x.Deadline >= request.DeadlineFrom.Value);

        if (request.DeadlineTo.HasValue)
            query = query.Where(x => x.Deadline <= request.DeadlineTo.Value);

        if (request.MinBudget.HasValue)
            query = query.Where(x => x.Budget >= request.MinBudget.Value);

        if (request.MaxBudget.HasValue)
            query = query.Where(x => x.Budget <= request.MaxBudget.Value);

        if (request.MinHourlyRate.HasValue)
            query = query.Where(x => x.HourlyRate >= request.MinHourlyRate.Value);

        if (request.MaxHourlyRate.HasValue)
            query = query.Where(x => x.HourlyRate <= request.MaxHourlyRate.Value);

        if (request.IsOverdue == true)
            query = query.Where(x => x.Deadline < DateTime.UtcNow);
        else if (request.IsOverdue == false)
            query = query.Where(x => x.Deadline >= DateTime.UtcNow);

        if (request.HasMembers.HasValue)
        {
            query = request.HasMembers.Value
                ? query.Where(x => _db.ProjectTeam.Any(pm => pm.ProjectId == x.Id))
                : query.Where(x => !_db.ProjectTeam.Any(pm => pm.ProjectId == x.Id));
        }

        if (request.IsEmpty.HasValue)
        {
            query = request.IsEmpty.Value
                ? query.Where(x => !_db.Tasks.Any(t => t.ProjectId == x.Id))
                : query.Where(x => _db.Tasks.Any(t => t.ProjectId == x.Id));
        }

        var paged = await query
            .OrderBy(x => x.Id)
            .Select(x => new ProjectItemDto
            {
                Id = x.Id,
                Name = x.Name,
                StartDate = x.StartDate,
                Deadline = x.Deadline,
                Budget = x.Budget,
                HourlyRate = x.HourlyRate
            })
            .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

        return new OperationResult<PagedResult<ProjectItemDto>>(paged);
    }
}