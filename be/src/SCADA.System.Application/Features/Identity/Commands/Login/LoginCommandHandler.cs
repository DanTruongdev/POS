using MediatR;
using Microsoft.AspNetCore.Identity;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.Features.Identity.DTOs;
using SCADA.System.Application.Interfaces;

namespace SCADA.System.Application.Features.Identity.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(IIdentityService identityService, ITokenService tokenService)
    {
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.GetUserByEmailAsync(request.Email);
        if (user == null)
            return Result<AuthResponse>.Failure("Invalid email or password.");

        var result = await _identityService.PasswordSignInAsync(user, request.Password, lockoutOnFailure: false, isPersistent: false);
        if (!result.Succeeded)
            return Result<AuthResponse>.Failure("Invalid email or password.");

        var roles = await _identityService.GetRolesAsync(user);
        var accessToken = await _tokenService.GenerateAccessTokenAsync(user, roles);
        var refreshToken = await _tokenService.GenerateRefreshTokenAsync(null);

        var response = new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            AccessTokenExpiration = DateTime.UtcNow.AddMinutes(15),
            RefreshTokenExpiration = refreshToken.Expires
        };

        return Result<AuthResponse>.Success(response);
    }
}
