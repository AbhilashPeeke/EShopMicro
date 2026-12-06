using Identity.API.Entities;

namespace Identity.API.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(User user);
}