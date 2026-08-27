using MediatR;
using SCADA.System.Application.Common.Models;

namespace SCADA.System.Application.Features.Identity.Queries.GetNewAccessToken;

public class GetNewAccessTokenQuery : IRequest<Result<string>>
{
    public string RefreshToken { get; set; } = string.Empty;
}
