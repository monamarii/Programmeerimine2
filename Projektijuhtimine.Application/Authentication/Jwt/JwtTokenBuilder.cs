using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
namespace Projektijuhtimine.Application.Authentication.Jwt;
public sealed class JwtTokenService
{
    private readonly JwtOptions _options; public JwtTokenService(IOptions<JwtOptions> options) => _options = options.Value;
    public string Create(int userId, string username) { if (Encoding.UTF8.GetByteCount(_options.Key) < 32) throw new InvalidOperationException("JWT võti peab olema vähemalt 32 baiti."); var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key)); var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); var token = new JwtSecurityToken(_options.Issuer, _options.Audience, new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()), new Claim(ClaimTypes.Name, username) }, expires: DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes), signingCredentials: creds); return new JwtSecurityTokenHandler().WriteToken(token); }
}
