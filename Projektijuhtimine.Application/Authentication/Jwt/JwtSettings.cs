namespace Projektijuhtimine.Application.Authentication.Jwt;
public sealed class JwtOptions { public string Issuer { get; set; } = "Projektijuhtimine"; public string Audience { get; set; } = "Projektijuhtimine.Client"; public string Key { get; set; } = string.Empty; public int ExpiryMinutes { get; set; } = 60; }
