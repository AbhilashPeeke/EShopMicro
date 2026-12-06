using Identity.API.Dtos;
using Identity.API.Entities;
using Identity.API.Repositories;

namespace Identity.API.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokens;

    public AuthService(IUserRepository users, ITokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public async Task<AuthResult> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _users.EmailExistsAsync(email))
            return new AuthResult(null, "Email is already registered.");

        var user = new User
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "User"   // never accept the role from the client
        };

        await _users.AddAsync(user);
        return new AuthResult(BuildResponse(user), null);
    }

    public async Task<AuthResult> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email);

        // Same message for "no user" and "wrong password" so attackers can't probe for emails
        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return new AuthResult(null, "Invalid email or password.");

        return new AuthResult(BuildResponse(user), null);
    }

    private AuthResponse BuildResponse(User user)
    {
        var (token, expires) = _tokens.CreateToken(user);
        return new AuthResponse(token, expires, user.Email, user.Role);
    }
}