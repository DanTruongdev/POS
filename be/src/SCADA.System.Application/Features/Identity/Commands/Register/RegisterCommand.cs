using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.Features.Identity.DTOs;

namespace SCADA.System.Application.Features.Identity.Commands.Register;

public class RegisterCommand : IRequest<Result<AuthResponse>>
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
