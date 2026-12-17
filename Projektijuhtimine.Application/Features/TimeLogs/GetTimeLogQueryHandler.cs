using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.TimeLogs;
public class GetTimeLogQueryHandler : IRequestHandler<GetTimeLogQuery, OperationResult<TimeLogDto>>
{
    private readonly ApplicationDbContext _db;
    public GetTimeLogQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<TimeLogDto>> Handle(GetTimeLogQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<TimeLogDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<TimeLogDto>(await _db.TimeLogs.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new TimeLogDto { Id = x.Id, TaskId = x.TaskId, Date = x.Date, Hours = x.Hours, UserId = x.UserId, Description = x.Description }).FirstOrDefaultAsync(cancellationToken));
    }
}
