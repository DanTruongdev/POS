using SCADA.System.Domain.Common;
using SCADA.System.Domain.Entities;

namespace SCADA.System.Domain.Events;

public class DeviceCreatedEvent : DomainEvent
{
    public Device Device { get; }

    public DeviceCreatedEvent(Device device)
    {
        Device = device;
    }
}
