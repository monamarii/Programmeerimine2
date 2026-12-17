using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.ProjectTeam;
public class GetProjectTeamQuery : IRequest<OperationResult<ProjectTeamDto>> { public int Id { get; set; } }
