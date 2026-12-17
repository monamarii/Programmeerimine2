using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Attachments;

public class SaveAttachmentCommand : IRequest<OperationResult<AttachmentDto>>
{
    public AttachmentDto Dto { get; set; } = new();
}

public class SaveAttachmentCommandHandler : IRequestHandler<SaveAttachmentCommand, OperationResult<AttachmentDto>>
{
    private readonly ApplicationDbContext _db;
    public SaveAttachmentCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<AttachmentDto>> Handle(SaveAttachmentCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto is null) return new OperationResult<AttachmentDto>().AddError("Andmed puuduvad.");
        if (!await _db.Tasks.AnyAsync(x => x.Id == dto.TaskId, cancellationToken)) return new OperationResult<AttachmentDto>().AddPropertyError("TaskId", "Valitud ülesannet ei leitud.");
        if (!await _db.Users.AnyAsync(x => x.Id == dto.UserId, cancellationToken)) return new OperationResult<AttachmentDto>().AddPropertyError("UserId", "Valitud kasutajat ei leitud.");
        if (string.IsNullOrWhiteSpace(dto.FileName)) return new OperationResult<AttachmentDto>().AddPropertyError("FileName", "Faili nimi on kohustuslik.");
        if (string.IsNullOrWhiteSpace(dto.FilePath)) return new OperationResult<AttachmentDto>().AddPropertyError("FilePath", "Faili asukoht on kohustuslik.");
        Attachment? item;
        if (dto.Id > 0)
        {
            item = await _db.Set<Attachment>().FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
            if (item is null) return new OperationResult<AttachmentDto>().AddError("Kirjet ei leitud.");
        }
        else
        {
            item = new Attachment();
            _db.Set<Attachment>().Add(item);
        }
        item.TaskId = dto.TaskId;
        item.FileName = dto.FileName;
        item.FilePath = dto.FilePath;
        item.UploadedAt = dto.UploadedAt;
        item.UserId = dto.UserId;
        await _db.SaveChangesAsync(cancellationToken);
        dto.Id = item.Id;
        return new OperationResult<AttachmentDto>(dto);
    }
}
