using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.DTOs;

namespace SCADA.System.Application.Features.Devices.Queries.GetDevices;

public class GetDevicesQuery : IRequest<Result<List<DeviceDto>>>
{
    public bool? IsEnabled { get; set; }
    public string? SearchTerm { get; set; }
}
