using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Domain.Entities;
using SCADA.System.Domain.Exceptions;
using SCADA.System.Domain.Interfaces;

namespace SCADA.System.Application.Features.Devices.Commands.UpdateDevice;

public class UpdateDeviceCommandHandler : IRequestHandler<UpdateDeviceCommand, Result<Guid>>
{
    private readonly IRepository<Device> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDeviceCommandHandler(
        IRepository<Device> repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(UpdateDeviceCommand request, CancellationToken cancellationToken)
    {
        var device = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (device == null)
            throw new NotFoundException(nameof(Device), request.Id);

        device.Name = request.Name;
        device.Description = request.Description;
        device.IpAddress = request.IpAddress;
        device.Port = request.Port;
        device.Status = request.Status;
        device.Protocol = request.Protocol;
        device.PollingIntervalMs = request.PollingIntervalMs;
        device.IsEnabled = request.IsEnabled;
        device.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(device, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(device.Id);
    }
}
