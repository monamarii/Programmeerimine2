using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using ProjectTeamEntity = Projektijuhtimine.Application.Data.ProjectTeam;

namespace Projektijuhtimine.Application.Features.ProjectTeam;

public class SaveProjectTeamCommand : IRequest<OperationResult<ProjectTeamDto>>
{
    public ProjectTeamDto Dto { get; set; } = new();
}

public class SaveProjectTeamCommandHandler : IRequestHandler<SaveProjectTeamCommand, OperationResult<ProjectTeamDto>>
{
    private readonly ApplicationDbContext _db;
    public SaveProjectTeamCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<ProjectTeamDto>> Handle(SaveProjectTeamCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto is null) return new OperationResult<ProjectTeamDto>().AddError("Andmed puuduvad.");
        if (!await _db.Projects.AnyAsync(x => x.Id == dto.ProjectId, cancellationToken)) return new OperationResult<ProjectTeamDto>().AddPropertyError("ProjectId", "Valitud projekti ei leitud.");
        if (!await _db.Users.AnyAsync(x => x.Id == dto.UserId, cancellationToken)) return new OperationResult<ProjectTeamDto>().AddPropertyError("UserId", "Valitud kasutajat ei leitud.");
        ProjectTeamEntity? item;
        if (dto.Id > 0)
        {
            item = await _db.Set<ProjectTeamEntity>().FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
            if (item is null) return new OperationResult<ProjectTeamDto>().AddError("Kirjet ei leitud.");
        }
        else
        {
            item = new ProjectTeamEntity();
            _db.Set<ProjectTeamEntity>().Add(item);
        }
        item.ProjectId = dto.ProjectId;
        item.UserId = dto.UserId;
        await _db.SaveChangesAsync(cancellationToken);
        dto.Id = item.Id;
        return new OperationResult<ProjectTeamDto>(dto);
    }
}
