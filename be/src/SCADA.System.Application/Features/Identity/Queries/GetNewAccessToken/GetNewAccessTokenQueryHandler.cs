using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.Interfaces;

namespace SCADA.System.Application.Features.Identity.Queries.GetNewAccessToken;

public class GetNewAccessTokenQueryHandler : IRequestHandler<GetNewAccessTokenQuery, Result<string>>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public GetNewAccessTokenQueryHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IIdentityService identityService,
        ITokenService tokenService)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<Result<string>> Handle(GetNewAccessTokenQuery request, CancellationToken cancellationToken)
    {
        var refreshToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);
        if (refreshToken == null || !refreshToken.IsActive)
            return Result<string>.Failure("Invalid refresh token.");

        var user = await _identityService.GetUserByIdAsync(refreshToken.UserId);
        if (user == null)
            return Result<string>.Failure("User not found.");

        var roles = await _identityService.GetRolesAsync(user);
        var accessToken = await _tokenService.GenerateAccessTokenAsync(user, roles);

        return Result<string>.Success(accessToken);
    }
}
