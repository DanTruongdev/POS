using SCADA.System.Domain.Common;
using SCADA.System.Domain.Enums;

namespace SCADA.System.Domain.Entities;

public class Device : BaseEntityAuditable
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public int Port { get; set; }
    public DeviceStatus Status { get; set; }
    public string? Protocol { get; set; }
    public int PollingIntervalMs { get; set; } = 1000;
    public bool IsEnabled { get; set; } = true;
}
