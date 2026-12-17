using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.TimeLogs;

public class ListTimeLogsQueryHandler : IRequestHandler<ListTimeLogsQuery, OperationResult<PagedResult<TimeLogItemDto>>>
{
    private readonly ApplicationDbContext _db;

    public ListTimeLogsQueryHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<PagedResult<TimeLogItemDto>>> Handle(
        ListTimeLogsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100)
        {
            return new OperationResult<PagedResult<TimeLogItemDto>>()
                .AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        }

        // Guaranteed 0-result conditions -> return empty PagedResult immediately
        bool guaranteedEmpty =
            (request.TaskId.HasValue && request.TaskId.Value <= 0) ||
            (request.UserId.HasValue && request.UserId.Value <= 0) ||
            (request.ProjectId.HasValue && request.ProjectId.Value <= 0) ||
            (request.DateFrom.HasValue && request.DateTo.HasValue && request.DateFrom > request.DateTo) ||
            (request.MinHours.HasValue && request.MaxHours.HasValue && request.MinHours > request.MaxHours) ||
            (request.MaxHours.HasValue && request.MaxHours.Value < 0);

        if (guaranteedEmpty)
        {
            var emptyResult = await _db.TimeLogs
                .AsNoTracking()
                .Where(_ => false)
                .OrderBy(x => x.Id)
                .Select(x => new TimeLogItemDto
                {
                    Id = x.Id,
                    TaskId = x.TaskId,
                    Date = x.Date,
                    Hours = x.Hours,
                    UserId = x.UserId,
                    Description = x.Description
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return new OperationResult<PagedResult<TimeLogItemDto>>(emptyResult);
        }

        var query = _db.TimeLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Filter))
        {
            var filter = request.Filter.Trim();
            query = query.Where(w => w.Description != null && w.Description.Contains(filter));
        }

        if (request.TaskId.HasValue)
            query = query.Where(w => w.TaskId == request.TaskId.Value);

        if (request.UserId.HasValue)
            query = query.Where(w => w.UserId == request.UserId.Value);

        if (request.ProjectId.HasValue)
        {
            query = query.Where(w => _db.Tasks.Any(t => t.Id == w.TaskId && t.ProjectId == request.ProjectId.Value));
        }

        if (request.DateFrom.HasValue)
            query = query.Where(w => w.Date >= request.DateFrom.Value);

        if (request.DateTo.HasValue)
            query = query.Where(w => w.Date <= request.DateTo.Value);

        if (request.MinHours.HasValue)
            query = query.Where(w => w.Hours >= request.MinHours.Value);

        if (request.MaxHours.HasValue)
            query = query.Where(w => w.Hours <= request.MaxHours.Value);

        if (request.IsDescriptionEmpty == true)
            query = query.Where(w => string.IsNullOrWhiteSpace(w.Description));
        else if (request.IsDescriptionEmpty == false)
            query = query.Where(w => !string.IsNullOrWhiteSpace(w.Description));

        if (request.IsTaskCompleted.HasValue)
        {
            query = query.Where(w => _db.Tasks.Any(t => t.Id == w.TaskId && t.IsCompleted == request.IsTaskCompleted.Value));
        }

        var paged = await query
            .OrderBy(w => w.Id)
            .Select(w => new TimeLogItemDto
            {
                Id = w.Id,
                TaskId = w.TaskId,
                Date = w.Date,
                Hours = w.Hours,
                UserId = w.UserId,
                Description = w.Description
            })
            .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

        return new OperationResult<PagedResult<TimeLogItemDto>>(paged);
    }
}