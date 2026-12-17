using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.TimeLogs;
public class GetTimeLogQuery : IRequest<OperationResult<TimeLogDto>> { public int Id { get; set; } }
