using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Users;
public class GetUserQuery : IRequest<OperationResult<UserDto>> { public int Id { get; set; } }
