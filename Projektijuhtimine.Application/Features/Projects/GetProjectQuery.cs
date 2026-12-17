using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Projects;
public class GetProjectQuery : IRequest<OperationResult<ProjectDto>> { public int Id { get; set; } }
