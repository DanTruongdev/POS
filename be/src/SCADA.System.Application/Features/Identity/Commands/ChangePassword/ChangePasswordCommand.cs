using MediatR;
using SCADA.System.Application.Common.Models;

namespace SCADA.System.Application.Features.Identity.Commands.ChangePassword;

public class ChangePasswordCommand : IRequest<Result>
{
    public Guid UserId { get; set; }
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
