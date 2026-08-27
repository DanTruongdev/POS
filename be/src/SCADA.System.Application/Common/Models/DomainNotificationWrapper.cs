using MediatR;
using SCADA.System.Domain.Common;

namespace SCADA.System.Application.Common.Models;

public class DomainNotificationWrapper<T> : INotification where T : DomainEvent
{
    public T DomainEvent { get; }

    public DomainNotificationWrapper(T domainEvent)
    {
        DomainEvent = domainEvent;
    }
}
