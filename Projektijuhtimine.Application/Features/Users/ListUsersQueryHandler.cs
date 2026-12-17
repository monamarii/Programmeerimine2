using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Users;

public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserItemDto>>>
{
    private readonly ApplicationDbContext _db;

    public ListUsersQueryHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<PagedResult<UserItemDto>>> Handle(
        ListUsersQuery request,
        CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100)
        {
            return new OperationResult<PagedResult<UserItemDto>>()
                .AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        }

        // Guaranteed 0-result conditions -> return empty PagedResult immediately
        bool guaranteedEmpty =
            (request.MinUserId.HasValue && request.MaxUserId.HasValue && request.MinUserId > request.MaxUserId) ||
            (request.MaxUserId.HasValue && request.MaxUserId.Value <= 0) ||
            (request.MinAssignedTasks.HasValue && request.MaxAssignedTasks.HasValue && request.MinAssignedTasks > request.MaxAssignedTasks) ||
            (request.MaxAssignedTasks.HasValue && request.MaxAssignedTasks.Value < 0);

        if (guaranteedEmpty)
        {
            var emptyResult = await _db.Users
                .AsNoTracking()
                .Where(_ => false)
                .OrderBy(x => x.Id)
                .Select(x => new UserItemDto
                {
                    Id = x.Id,
                    Username = x.Username,
                    Email = x.Email
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return new OperationResult<PagedResult<UserItemDto>>(emptyResult);
        }

        var query = _db.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Filter))
        {
            var filter = request.Filter.Trim();
            query = query.Where(u =>
                (u.Username != null && u.Username.Contains(filter)) ||
                (u.Email != null && u.Email.Contains(filter)));
        }

        if (!string.IsNullOrWhiteSpace(request.EmailDomain))
        {
            var domain = request.EmailDomain.Trim();
            if (!domain.StartsWith('@')) domain = "@" + domain;
            query = query.Where(u => u.Email != null && u.Email.EndsWith(domain));
        }

        if (request.MinUserId.HasValue)
            query = query.Where(u => u.Id >= request.MinUserId.Value);

        if (request.MaxUserId.HasValue)
            query = query.Where(u => u.Id <= request.MaxUserId.Value);

        if (request.MinAssignedTasks.HasValue)
            query = query.Where(u => _db.Tasks.Count(t => t.ResponsibleUserId == u.Id) >= request.MinAssignedTasks.Value);

        if (request.MaxAssignedTasks.HasValue)
            query = query.Where(u => _db.Tasks.Count(t => t.ResponsibleUserId == u.Id) <= request.MaxAssignedTasks.Value);

        if (request.HasEmail == true)
            query = query.Where(u => !string.IsNullOrWhiteSpace(u.Email));
        else if (request.HasEmail == false)
            query = query.Where(u => string.IsNullOrWhiteSpace(u.Email));

        if (request.IsProjectMember.HasValue)
        {
            query = request.IsProjectMember.Value
                ? query.Where(u => _db.ProjectTeam.Any(pm => pm.UserId == u.Id))
                : query.Where(u => !_db.ProjectTeam.Any(pm => pm.UserId == u.Id));
        }

        if (request.HasOpenTasks.HasValue)
        {
            query = request.HasOpenTasks.Value
                ? query.Where(u => _db.Tasks.Any(t => t.ResponsibleUserId == u.Id && !t.IsCompleted))
                : query.Where(u => !_db.Tasks.Any(t => t.ResponsibleUserId == u.Id && !t.IsCompleted));
        }

        var paged = await query
            .OrderBy(u => u.Id)
            .Select(u => new UserItemDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email
            })
            .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

        return new OperationResult<PagedResult<UserItemDto>>(paged);
    }
}