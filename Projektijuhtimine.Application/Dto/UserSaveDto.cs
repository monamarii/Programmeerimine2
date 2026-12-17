namespace Projektijuhtimine.Application.Dto;

// Parool saadetakse ainult salvestamisel; seda ei tagastata kasutaja päringutes.
public class UserSaveDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
