using System.ComponentModel.DataAnnotations;

namespace Identity.API.Dtos;

public record RegisterDto(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password);

public record LoginDto(
    [Required] string Email,
    [Required] string Password);

public record AuthResponse(string Token, DateTime ExpiresAtUtc, string Email, string Role);

public record AuthResult(AuthResponse? Response, string? Error);