using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Authentication;
using Projektijuhtimine.Application.Authentication.Jwt;
using Projektijuhtimine.Application.Data;
namespace Projektijuhtimine.WebAPI.Controllers;
[AllowAnonymous]
[Route("api/[controller]")]
[ApiController]
public class AuthenticationController : ControllerBase
{
 private readonly ApplicationDbContext _db; private readonly JwtTokenService _tokens;
 public AuthenticationController(ApplicationDbContext db, JwtTokenService tokens) { _db=db; _tokens=tokens; }
 [HttpPost("login")] public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
 { if(string.IsNullOrWhiteSpace(request.Username)||string.IsNullOrWhiteSpace(request.Password)) return BadRequest(new { message="Kasutajanimi ja parool on kohustuslikud." });
 var user=await _db.Users.AsNoTracking().FirstOrDefaultAsync(x=>x.Username==request.Username,ct); if(user is null || !PasswordHelper.Verify(request.Password,user.Password)) return Unauthorized(new { message="Vale kasutajanimi või parool." });
 return Ok(new { accessToken=_tokens.Create(user.Id,user.Username), tokenType="Bearer" }); }
 public sealed class LoginRequest { public string Username {get;set;}=""; public string Password {get;set;}=""; }
}
