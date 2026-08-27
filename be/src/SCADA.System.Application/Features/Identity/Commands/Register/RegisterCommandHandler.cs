using MediatR;
using Microsoft.AspNetCore.Identity;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.Features.Identity.DTOs;
using SCADA.System.Application.Interfaces;

namespace SCADA.System.Application.Features.Identity.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponse>>
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public RegisterCommandHandler(IIdentityService identityService, ITokenService tokenService)
    {
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<Result<AuthResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _identityService.GetUserByEmailAsync(request.Email);
        if (existingUser != null)
            return Result<AuthResponse>.Failure("Email already exists.");

        var (result, user) = await _identityService.CreateUserAsync(request.UserName, request.Email, request.Password);
        if (!result.IsSuccess || user == null)
            return Result<AuthResponse>.Failure(result.Errors);

        await _identityService.AddToRoleAsync(user, "User");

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
