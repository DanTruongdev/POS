using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.Interfaces;

namespace SCADA.System.Application.Features.Identity.Commands.ChangePassword;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Result>
{
    private readonly IIdentityService _identityService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public ChangePasswordCommandHandler(
        IIdentityService identityService,
        IRefreshTokenRepository refreshTokenRepository)
    {
        _identityService = identityService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.GetUserByIdAsync(request.UserId);
        if (user == null)
            return Result.Failure("User not found.");

        var result = await _identityService.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.IsSuccess)
            return Result.Failure(result.Errors);

        await _refreshTokenRepository.RevokeAllUserTokensAsync(request.UserId, null, cancellationToken);

        return Result.Success();
    }
}
