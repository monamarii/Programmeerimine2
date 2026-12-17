using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Tasks;

public class DeleteTaskCommand : IRequest<OperationResult>
{
    public int Id { get; set; }
}

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, OperationResult>
{
    private readonly ApplicationDbContext _db;
    public DeleteTaskCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult().AddPropertyError("Id", "Id peab olema positiivne.");
        var item = await _db.Set<ProjectTask>().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (item is null) return new OperationResult().AddError("Kirjet ei leitud.");
        _db.Set<ProjectTask>().Remove(item);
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
