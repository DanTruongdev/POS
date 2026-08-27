using MediatR;
using SCADA.System.Application.Common.Models;

namespace SCADA.System.Application.Features.Identity.Commands.Logout;

public class LogoutCommand : IRequest<Result>
{
    public string RefreshToken { get; set; } = string.Empty;
}
