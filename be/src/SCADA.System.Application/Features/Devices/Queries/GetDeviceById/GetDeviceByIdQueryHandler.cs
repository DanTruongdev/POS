using AutoMapper;
using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.DTOs;
using SCADA.System.Domain.Entities;
using SCADA.System.Domain.Exceptions;
using SCADA.System.Domain.Interfaces;

namespace SCADA.System.Application.Features.Devices.Queries.GetDeviceById;

public class GetDeviceByIdQueryHandler : IRequestHandler<GetDeviceByIdQuery, Result<DeviceDto>>
{
    private readonly IRepository<Device> _repository;
    private readonly IMapper _mapper;

    public GetDeviceByIdQueryHandler(IRepository<Device> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<DeviceDto>> Handle(GetDeviceByIdQuery request, CancellationToken cancellationToken)
    {
        var device = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (device == null)
            throw new NotFoundException(nameof(Device), request.Id);

        var dto = _mapper.Map<DeviceDto>(device);
        return Result<DeviceDto>.Success(dto);
    }
}
