using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.Features.Identity.DTOs;

namespace SCADA.System.Application.Features.Identity.Commands.RefreshToken;

public class RefreshTokenCommand : IRequest<Result<AuthResponse>>
{
    public string Token { get; set; } = string.Empty;
}
