using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Projects;

public class SaveProjectCommand : IRequest<OperationResult<ProjectDto>>
{
    public ProjectDto Dto { get; set; } = new();
}

public class SaveProjectCommandHandler : IRequestHandler<SaveProjectCommand, OperationResult<ProjectDto>>
{
    private readonly ApplicationDbContext _db;
    public SaveProjectCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<ProjectDto>> Handle(SaveProjectCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto is null) return new OperationResult<ProjectDto>().AddError("Andmed puuduvad.");
        if (string.IsNullOrWhiteSpace(dto.Name)) return new OperationResult<ProjectDto>().AddPropertyError("Name", "Projekti nimi on kohustuslik.");
        if (dto.Deadline < dto.StartDate) return new OperationResult<ProjectDto>().AddPropertyError("Deadline", "Tähtaeg ei saa olla alguskuupäevast varasem.");
        Project? item;
        if (dto.Id > 0)
        {
            item = await _db.Set<Project>().FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
            if (item is null) return new OperationResult<ProjectDto>().AddError("Kirjet ei leitud.");
        }
        else
        {
            item = new Project();
            _db.Set<Project>().Add(item);
        }
        item.Name = dto.Name;
        item.StartDate = dto.StartDate;
        item.Deadline = dto.Deadline;
        item.Budget = dto.Budget;
        item.HourlyRate = dto.HourlyRate;
        await _db.SaveChangesAsync(cancellationToken);
        dto.Id = item.Id;
        return new OperationResult<ProjectDto>(dto);
    }
}
