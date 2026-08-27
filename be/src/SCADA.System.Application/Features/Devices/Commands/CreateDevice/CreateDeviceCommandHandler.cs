using AutoMapper;
using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Domain.Entities;
using SCADA.System.Domain.Enums;
using SCADA.System.Domain.Events;
using SCADA.System.Domain.Interfaces;

namespace SCADA.System.Application.Features.Devices.Commands.CreateDevice;

public class CreateDeviceCommandHandler : IRequestHandler<CreateDeviceCommand, Result<Guid>>
{
    private readonly IRepository<Device> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateDeviceCommandHandler(
        IRepository<Device> repository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(CreateDeviceCommand request, CancellationToken cancellationToken)
    {
        var device = new Device
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            IpAddress = request.IpAddress,
            Port = request.Port,
            Protocol = request.Protocol,
            PollingIntervalMs = request.PollingIntervalMs,
            IsEnabled = request.IsEnabled,
            Status = DeviceStatus.Unknown,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(device, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(device.Id);
    }
}
