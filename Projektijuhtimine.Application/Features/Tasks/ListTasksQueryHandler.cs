using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Tasks;

public class ListTasksQueryHandler : IRequestHandler<ListTasksQuery, OperationResult<PagedResult<TaskItemDto>>>
{
    private readonly ApplicationDbContext _db;

    public ListTasksQueryHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<PagedResult<TaskItemDto>>> Handle(
        ListTasksQuery request,
        CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100)
        {
            return new OperationResult<PagedResult<TaskItemDto>>()
                .AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        }

        // Guaranteed 0-result conditions -> return empty PagedResult immediately
        bool guaranteedEmpty =
            (request.ProjectId.HasValue && request.ProjectId.Value <= 0) ||
            (request.ResponsibleUserId.HasValue && request.ResponsibleUserId.Value <= 0) ||
            (request.StartDateFrom.HasValue && request.StartDateTo.HasValue && request.StartDateFrom > request.StartDateTo) ||
            (request.MinEstimatedHours.HasValue && request.MaxEstimatedHours.HasValue && request.MinEstimatedHours > request.MaxEstimatedHours) ||
            (request.MinFixedPrice.HasValue && request.MaxFixedPrice.HasValue && request.MinFixedPrice > request.MaxFixedPrice);

        if (guaranteedEmpty)
        {
            var emptyResult = await _db.Tasks
                .AsNoTracking()
                .Where(_ => false)
                .OrderBy(x => x.Id)
                .Select(x => new TaskItemDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    ProjectId = x.ProjectId,
                    StartDate = x.StartDate,
                    EstimatedHours = x.EstimatedHours,
                    FixedPrice = x.FixedPrice,
                    ResponsibleUserId = x.ResponsibleUserId,
                    Description = x.Description,
                    IsCompleted = x.IsCompleted
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return new OperationResult<PagedResult<TaskItemDto>>(emptyResult);
        }

        var query = _db.Tasks.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Filter))
        {
            var filter = request.Filter.Trim();
            query = query.Where(x =>
                (x.Title != null && x.Title.Contains(filter)) ||
                (x.Description != null && x.Description.Contains(filter)));
        }

        if (request.ProjectId.HasValue)
        {
            query = query.Where(x => x.ProjectId == request.ProjectId.Value);
        }

        if (request.ResponsibleUserId.HasValue)
        {
            query = query.Where(x => x.ResponsibleUserId == request.ResponsibleUserId.Value);
        }

        if (request.StartDateFrom.HasValue)
        {
            query = query.Where(x => x.StartDate >= request.StartDateFrom.Value);
        }

        if (request.StartDateTo.HasValue)
        {
            query = query.Where(x => x.StartDate <= request.StartDateTo.Value);
        }

        if (request.MinEstimatedHours.HasValue)
        {
            query = query.Where(x => x.EstimatedHours >= request.MinEstimatedHours.Value);
        }

        if (request.MaxEstimatedHours.HasValue)
        {
            query = query.Where(x => x.EstimatedHours <= request.MaxEstimatedHours.Value);
        }

        if (request.MinFixedPrice.HasValue)
        {
            query = query.Where(x => x.FixedPrice.HasValue && x.FixedPrice.Value >= request.MinFixedPrice.Value);
        }

        if (request.MaxFixedPrice.HasValue)
        {
            query = query.Where(x => x.FixedPrice.HasValue && x.FixedPrice.Value <= request.MaxFixedPrice.Value);
        }

        if (request.IsCompleted.HasValue)
        {
            query = query.Where(x => x.IsCompleted == request.IsCompleted.Value);
        }

        if (request.IsDescriptionEmpty == true)
        {
            query = query.Where(x => string.IsNullOrWhiteSpace(x.Description));
        }
        else if (request.IsDescriptionEmpty == false)
        {
            query = query.Where(x => !string.IsNullOrWhiteSpace(x.Description));
        }

        var paged = await query
            .OrderBy(x => x.Id)
            .Select(x => new TaskItemDto
            {
                Id = x.Id,
                Title = x.Title,
                ProjectId = x.ProjectId,
                StartDate = x.StartDate,
                EstimatedHours = x.EstimatedHours,
                FixedPrice = x.FixedPrice,
                ResponsibleUserId = x.ResponsibleUserId,
                Description = x.Description,
                IsCompleted = x.IsCompleted
            })
            .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

        return new OperationResult<PagedResult<TaskItemDto>>(paged);
    }
}