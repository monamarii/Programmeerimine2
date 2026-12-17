using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Attachments;
public class GetAttachmentQuery : IRequest<OperationResult<AttachmentDto>> { public int Id { get; set; } }
