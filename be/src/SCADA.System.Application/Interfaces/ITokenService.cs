using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using SCADA.System.Domain.Entities;

namespace SCADA.System.Application.Interfaces;

public interface ITokenService
{
    Task<string> GenerateAccessTokenAsync(IdentityUser<Guid> user, IList<string> roles);
    Task<RefreshToken> GenerateRefreshTokenAsync(string? ipAddress);
    ClaimsPrincipal? ValidateToken(string token);
}
