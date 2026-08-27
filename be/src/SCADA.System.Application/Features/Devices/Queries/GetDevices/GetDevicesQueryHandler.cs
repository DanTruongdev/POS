using AutoMapper;
using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.DTOs;
using SCADA.System.Domain.Entities;
using SCADA.System.Domain.Interfaces;

namespace SCADA.System.Application.Features.Devices.Queries.GetDevices;

public class GetDevicesQueryHandler : IRequestHandler<GetDevicesQuery, Result<List<DeviceDto>>>
{
    private readonly IRepository<Device> _repository;
    private readonly IMapper _mapper;

    public GetDevicesQueryHandler(IRepository<Device> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<List<DeviceDto>>> Handle(GetDevicesQuery request, CancellationToken cancellationToken)
    {
        var devices = await _repository.GetAllAsync(cancellationToken);

        if (request.IsEnabled.HasValue)
            devices = devices.Where(d => d.IsEnabled == request.IsEnabled.Value).ToList();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            devices = devices.Where(d => d.Name.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase)).ToList();

        var dtos = _mapper.Map<List<DeviceDto>>(devices);
        return Result<List<DeviceDto>>.Success(dtos);
    }
}
