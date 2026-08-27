using MediatR;
using Microsoft.Extensions.Logging;
using SCADA.System.Application.Common.Models;
using SCADA.System.Domain.Events;

namespace SCADA.System.Application.Features.Devices.EventHandlers;

public class DeviceCreatedEventHandler : INotificationHandler<DomainNotificationWrapper<DeviceCreatedEvent>>
{
    private readonly ILogger<DeviceCreatedEventHandler> _logger;

    public DeviceCreatedEventHandler(ILogger<DeviceCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(DomainNotificationWrapper<DeviceCreatedEvent> notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Device created: {DeviceName} ({DeviceId})",
            notification.DomainEvent.Device.Name, notification.DomainEvent.Device.Id);

        return Task.CompletedTask;
    }
}
