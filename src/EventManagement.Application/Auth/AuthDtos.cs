using System.ComponentModel.DataAnnotations;

namespace EventManagement.Application.Auth;

public record RegisterRequest(
    [Required, StringLength(100)] string FullName,
    [Required, EmailAddress] string Email,
    [Required, MinLength(8)] string Password);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record AuthResponse(
    string Token,
    DateTime ExpiresAt,
    string Email,
    string FullName,
    IList<string> Roles);

public record AuthResult(bool Succeeded, AuthResponse? Data, IEnumerable<string> Errors);