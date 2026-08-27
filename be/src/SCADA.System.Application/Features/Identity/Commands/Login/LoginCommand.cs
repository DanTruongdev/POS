using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.Features.Identity.DTOs;

namespace SCADA.System.Application.Features.Identity.Commands.Login;

public class LoginCommand : IRequest<Result<AuthResponse>>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
