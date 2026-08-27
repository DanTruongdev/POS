using FluentAssertions;
using Moq;
using SCADA.System.Application.Features.Devices.Commands.CreateDevice;
using SCADA.System.Domain.Entities;
using SCADA.System.Domain.Enums;
using SCADA.System.Domain.Interfaces;

namespace SCADA.System.UnitTests.Features.Devices.Commands;

public class CreateDeviceCommandHandlerTests
{
    private readonly Mock<IRepository<Device>> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreateDeviceCommandHandler _handler;

    public CreateDeviceCommandHandlerTests()
    {
        _repositoryMock = new Mock<IRepository<Device>>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new CreateDeviceCommandHandler(
            _repositoryMock.Object,
            _unitOfWorkMock.Object,
            new Mock<AutoMapper.IMapper>().Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsSuccess()
    {
        // Arrange
        var command = new CreateDeviceCommand
        {
            Name = "Test Device",
            Description = "Test Description",
            IpAddress = "192.168.1.100",
            Port = 502,
            Protocol = "Modbus",
            PollingIntervalMs = 1000,
            IsEnabled = true
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Device>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
