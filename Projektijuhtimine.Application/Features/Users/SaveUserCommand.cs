using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Authentication;

namespace Projektijuhtimine.Application.Features.Users;

public class SaveUserCommand : IRequest<OperationResult<UserDto>>
{
    public UserDto Dto { get; set; } = new();
    public string Password { get; set; } = string.Empty;
}

public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult<UserDto>>
{
    private readonly ApplicationDbContext _db;
    public SaveUserCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<UserDto>> Handle(SaveUserCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto is null) return new OperationResult<UserDto>().AddError("Andmed puuduvad.");
        if (string.IsNullOrWhiteSpace(dto.Username)) return new OperationResult<UserDto>().AddPropertyError("Username", "Kasutajanimi on kohustuslik.");
        if (string.IsNullOrWhiteSpace(dto.Email) || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(dto.Email)) return new OperationResult<UserDto>().AddPropertyError("Email", "Sisesta korrektne e-posti aadress.");
        if (dto.Id <= 0 && string.IsNullOrWhiteSpace(request.Password)) return new OperationResult<UserDto>().AddPropertyError("Password", "Parool on kohustuslik.");
        User? item;
        if (dto.Id > 0)
        {
            item = await _db.Set<User>().FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
            if (item is null) return new OperationResult<UserDto>().AddError("Kirjet ei leitud.");
        }
        else
        {
            item = new User();
            _db.Set<User>().Add(item);
        }
                item.Username = dto.Username;
        item.Email = dto.Email;
        if (!string.IsNullOrWhiteSpace(request.Password)) item.Password = PasswordHelper.Hash(request.Password);
        await _db.SaveChangesAsync(cancellationToken);
        dto.Id = item.Id;
        return new OperationResult<UserDto>(dto);
    }
}
