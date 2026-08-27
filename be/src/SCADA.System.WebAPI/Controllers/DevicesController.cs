using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.DTOs;
using SCADA.System.Application.Features.Devices.Commands.CreateDevice;
using SCADA.System.Application.Features.Devices.Commands.UpdateDevice;
using SCADA.System.Application.Features.Devices.Queries.GetDeviceById;
using SCADA.System.Application.Features.Devices.Queries.GetDevices;

namespace SCADA.System.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DevicesController : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(Result<List<DeviceDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetDevicesQuery query, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<DeviceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<DeviceDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetDeviceByIdQuery { Id = id };
        var result = await Mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateDeviceRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateDeviceCommand
        {
            Name = request.Name,
            Description = request.Description,
            IpAddress = request.IpAddress,
            Port = request.Port,
            Protocol = request.Protocol,
            PollingIntervalMs = request.PollingIntervalMs,
            IsEnabled = request.IsEnabled
        };

        var result = await Mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDeviceRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateDeviceCommand
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            IpAddress = request.IpAddress,
            Port = request.Port,
            Status = request.Status,
            Protocol = request.Protocol,
            PollingIntervalMs = request.PollingIntervalMs,
            IsEnabled = request.IsEnabled
        };

        var result = await Mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}

public class CreateDeviceRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public int Port { get; set; }
    public string? Protocol { get; set; }
    public int PollingIntervalMs { get; set; } = 1000;
    public bool IsEnabled { get; set; } = true;
}

public class UpdateDeviceRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public int Port { get; set; }
    public Domain.Enums.DeviceStatus Status { get; set; }
    public string? Protocol { get; set; }
    public int PollingIntervalMs { get; set; } = 1000;
    public bool IsEnabled { get; set; } = true;
}
