using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.DTOs;

namespace SCADA.System.Application.Features.Devices.Queries.GetDeviceById;

public class GetDeviceByIdQuery : IRequest<Result<DeviceDto>>
{
    public Guid Id { get; set; }
}
