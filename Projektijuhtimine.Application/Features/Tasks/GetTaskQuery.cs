using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Tasks;
public class GetTaskQuery : IRequest<OperationResult<TaskDto>> { public int Id { get; set; } }
