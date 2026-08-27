using SCADA.System.Domain.Entities;
using SCADA.System.Domain.Interfaces;

namespace SCADA.System.Application.Interfaces;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
    Task RevokeAllUserTokensAsync(Guid userId, string? replacedByToken, CancellationToken cancellationToken = default);
}
