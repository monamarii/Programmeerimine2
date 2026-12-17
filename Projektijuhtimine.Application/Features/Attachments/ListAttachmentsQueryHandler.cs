using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Paging;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Attachments;

public class ListAttachmentsQueryHandler : IRequestHandler<ListAttachmentsQuery, OperationResult<PagedResult<AttachmentItemDto>>>
{
    private readonly ApplicationDbContext _db;

    public ListAttachmentsQueryHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<PagedResult<AttachmentItemDto>>> Handle(
        ListAttachmentsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100)
        {
            return new OperationResult<PagedResult<AttachmentItemDto>>()
                .AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        }

        // Guaranteed 0-result conditions -> return empty PagedResult immediately
        bool guaranteedEmpty =
            (request.TaskId.HasValue && request.TaskId.Value <= 0) ||
            (request.UserId.HasValue && request.UserId.Value <= 0) ||
            (request.UploadedFrom.HasValue && request.UploadedTo.HasValue && request.UploadedFrom > request.UploadedTo);

        if (guaranteedEmpty)
        {
            var emptyResult = await _db.Attachments
                .AsNoTracking()
                .Where(_ => false)
                .OrderBy(x => x.Id)
                .Select(x => new AttachmentItemDto
                {
                    Id = x.Id,
                    TaskId = x.TaskId,
                    FileName = x.FileName,
                    FilePath = x.FilePath,
                    UploadedAt = x.UploadedAt,
                    UserId = x.UserId
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return new OperationResult<PagedResult<AttachmentItemDto>>(emptyResult);
        }

        var query = _db.Attachments.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Filter))
        {
            var filter = request.Filter.Trim();
            query = query.Where(x =>
                (x.FileName != null && x.FileName.Contains(filter)) ||
                (x.FilePath != null && x.FilePath.Contains(filter)));
        }

        if (!string.IsNullOrWhiteSpace(request.FileExtension))
        {
            var ext = request.FileExtension.Trim();
            if (!ext.StartsWith('.')) ext = "." + ext;
            query = query.Where(x => x.FileName != null && x.FileName.EndsWith(ext));
        }

        if (request.TaskId.HasValue)
            query = query.Where(x => x.TaskId == request.TaskId.Value);

        if (request.UserId.HasValue)
            query = query.Where(x => x.UserId == request.UserId.Value);

        if (request.UploadedFrom.HasValue)
            query = query.Where(x => x.UploadedAt >= request.UploadedFrom.Value);

        if (request.UploadedTo.HasValue)
            query = query.Where(x => x.UploadedAt <= request.UploadedTo.Value);

        if (request.IsFilePathEmpty == true)
            query = query.Where(x => string.IsNullOrWhiteSpace(x.FilePath));
        else if (request.IsFilePathEmpty == false)
            query = query.Where(x => !string.IsNullOrWhiteSpace(x.FilePath));

        if (request.IsTaskCompleted.HasValue)
        {
            query = query.Where(x =>
                _db.Tasks.Any(t => t.Id == x.TaskId && t.IsCompleted == request.IsTaskCompleted.Value));
        }

        var paged = await query
            .OrderBy(x => x.Id)
            .Select(x => new AttachmentItemDto
            {
                Id = x.Id,
                TaskId = x.TaskId,
                FileName = x.FileName,
                FilePath = x.FilePath,
                UploadedAt = x.UploadedAt,
                UserId = x.UserId
            })
            .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

        return new OperationResult<PagedResult<AttachmentItemDto>>(paged);
    }
}