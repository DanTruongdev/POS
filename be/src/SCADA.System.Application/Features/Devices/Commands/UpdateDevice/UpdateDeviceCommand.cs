using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Domain.Enums;

namespace SCADA.System.Application.Features.Devices.Commands.UpdateDevice;

public class UpdateDeviceCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public int Port { get; set; }
    public DeviceStatus Status { get; set; }
    public string? Protocol { get; set; }
    public int PollingIntervalMs { get; set; } = 1000;
    public bool IsEnabled { get; set; } = true;
}
