using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Users;
public class GetUserQueryHandler : IRequestHandler<GetUserQuery, OperationResult<UserDto>>
{
    private readonly ApplicationDbContext _db;
    public GetUserQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<UserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<UserDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<UserDto>(await _db.Users.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new UserDto { Id = x.Id, Username = x.Username, Email = x.Email }).FirstOrDefaultAsync(cancellationToken));
    }
}
