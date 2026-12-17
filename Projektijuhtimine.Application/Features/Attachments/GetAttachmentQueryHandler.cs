using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Attachments;
public class GetAttachmentQueryHandler : IRequestHandler<GetAttachmentQuery, OperationResult<AttachmentDto>>
{
    private readonly ApplicationDbContext _db;
    public GetAttachmentQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<AttachmentDto>> Handle(GetAttachmentQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<AttachmentDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<AttachmentDto>(await _db.Attachments.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new AttachmentDto { Id = x.Id, TaskId = x.TaskId, FileName = x.FileName, FilePath = x.FilePath, UploadedAt = x.UploadedAt, UserId = x.UserId }).FirstOrDefaultAsync(cancellationToken));
    }
}
