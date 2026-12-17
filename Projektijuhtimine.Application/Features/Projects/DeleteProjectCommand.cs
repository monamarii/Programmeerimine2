using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Projects;

public class DeleteProjectCommand : IRequest<OperationResult>
{
    public int Id { get; set; }
}

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand, OperationResult>
{
    private readonly ApplicationDbContext _db;
    public DeleteProjectCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult().AddPropertyError("Id", "Id peab olema positiivne.");
        var item = await _db.Set<Project>().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (item is null) return new OperationResult().AddError("Kirjet ei leitud.");
        _db.Set<Project>().Remove(item);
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
