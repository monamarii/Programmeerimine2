using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.ProjectTeam;
public class GetProjectTeamQueryHandler : IRequestHandler<GetProjectTeamQuery, OperationResult<ProjectTeamDto>>
{
    private readonly ApplicationDbContext _db;
    public GetProjectTeamQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<ProjectTeamDto>> Handle(GetProjectTeamQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<ProjectTeamDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<ProjectTeamDto>(await _db.ProjectTeam.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new ProjectTeamDto { Id = x.Id, ProjectId = x.ProjectId, UserId = x.UserId }).FirstOrDefaultAsync(cancellationToken));
    }
}
