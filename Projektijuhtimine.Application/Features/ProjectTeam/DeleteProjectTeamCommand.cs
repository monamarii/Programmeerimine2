using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Infrastructure.Results;
using ProjectTeamEntity = Projektijuhtimine.Application.Data.ProjectTeam;

namespace Projektijuhtimine.Application.Features.ProjectTeam;

public class DeleteProjectTeamCommand : IRequest<OperationResult>
{
    public int Id { get; set; }
}

public class DeleteProjectMemberCommandHandler : IRequestHandler<DeleteProjectTeamCommand, OperationResult>
{
    private readonly ApplicationDbContext _db;
    public DeleteProjectMemberCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult> Handle(DeleteProjectTeamCommand request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult().AddPropertyError("Id", "Id peab olema positiivne.");
        var item = await _db.Set<ProjectTeamEntity>().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (item is null) return new OperationResult().AddError("Kirjet ei leitud.");
        _db.Set<ProjectTeamEntity>().Remove(item);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            return new OperationResult();
        }
        catch (DbUpdateException)
        {
            return new OperationResult().AddError("Kirjet ei saa kustutada, sest seda kasutatakse teistes kirjetes.");
        }
    }
}
