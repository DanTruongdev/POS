using SCADA.System.Application.Common.Mappings;
using SCADA.System.Domain.Entities;
using SCADA.System.Domain.Enums;

namespace SCADA.System.Application.DTOs;

public class DeviceDto : IMapFrom<Device>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public int Port { get; set; }
    public DeviceStatus Status { get; set; }
    public string? Protocol { get; set; }
    public int PollingIntervalMs { get; set; }
    public bool IsEnabled { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
