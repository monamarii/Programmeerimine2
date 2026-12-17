using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.TimeLogs;

public class SaveTimeLogCommand : IRequest<OperationResult<TimeLogDto>>
{
    public TimeLogDto Dto { get; set; } = new();
}

public class SaveTimeLogCommandHandler : IRequestHandler<SaveTimeLogCommand, OperationResult<TimeLogDto>>
{
    private readonly ApplicationDbContext _db;
    public SaveTimeLogCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<TimeLogDto>> Handle(SaveTimeLogCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto is null) return new OperationResult<TimeLogDto>().AddError("Andmed puuduvad.");
        if (!await _db.Tasks.AnyAsync(x => x.Id == dto.TaskId, cancellationToken)) return new OperationResult<TimeLogDto>().AddPropertyError("TaskId", "Valitud ülesannet ei leitud.");
        if (!await _db.Users.AnyAsync(x => x.Id == dto.UserId, cancellationToken)) return new OperationResult<TimeLogDto>().AddPropertyError("UserId", "Valitud kasutajat ei leitud.");
        if (dto.Hours <= 0) return new OperationResult<TimeLogDto>().AddPropertyError("Hours", "Tunnid peavad olema suuremad kui null.");
        TimeLog? item;
        if (dto.Id > 0)
        {
            item = await _db.Set<TimeLog>().FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
            if (item is null) return new OperationResult<TimeLogDto>().AddError("Kirjet ei leitud.");
        }
        else
        {
            item = new TimeLog();
            _db.Set<TimeLog>().Add(item);
        }
                item.TaskId = dto.TaskId;
        item.Date = dto.Date;
        item.Hours = dto.Hours;
        item.UserId = dto.UserId;
        item.Description = dto.Description;
        await _db.SaveChangesAsync(cancellationToken);
        dto.Id = item.Id;
        return new OperationResult<TimeLogDto>(dto);
    }
}
