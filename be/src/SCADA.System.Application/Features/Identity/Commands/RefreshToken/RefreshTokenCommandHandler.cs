using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.Features.Identity.DTOs;
using SCADA.System.Application.Interfaces;
using SCADA.System.Domain.Entities;
using SCADA.System.Domain.Interfaces;

namespace SCADA.System.Application.Features.Identity.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IIdentityService identityService,
        ITokenService tokenService)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await _refreshTokenRepository.GetByTokenAsync(request.Token, cancellationToken);
        if (refreshToken == null || !refreshToken.IsActive)
            return Result<AuthResponse>.Failure("Invalid refresh token.");

        var user = await _identityService.GetUserByIdAsync(refreshToken.UserId);
        if (user == null)
            return Result<AuthResponse>.Failure("User not found.");

        refreshToken.IsRevoked = true;
        refreshToken.RevokedAt = DateTime.UtcNow;
        refreshToken.ReplacedByToken = request.Token;
        await _refreshTokenRepository.UpdateAsync(refreshToken, cancellationToken);

        var roles = await _identityService.GetRolesAsync(user);
        var newAccessToken = await _tokenService.GenerateAccessTokenAsync(user, roles);
        var newRefreshToken = await _tokenService.GenerateRefreshTokenAsync(refreshToken.CreatedByIp);
        await _refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);

        var response = new AuthResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken.Token,
            AccessTokenExpiration = DateTime.UtcNow.AddMinutes(15),
            RefreshTokenExpiration = newRefreshToken.Expires
        };

        return Result<AuthResponse>.Success(response);
    }
}
