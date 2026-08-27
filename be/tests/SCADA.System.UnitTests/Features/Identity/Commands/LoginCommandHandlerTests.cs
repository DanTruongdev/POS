using FluentAssertions;
using Moq;
using SCADA.System.Application.Features.Identity.Commands.Login;
using SCADA.System.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace SCADA.System.UnitTests.Features.Identity.Commands;

public class LoginCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _identityServiceMock = new Mock<IIdentityService>();
        _tokenServiceMock = new Mock<ITokenService>();
        _handler = new LoginCommandHandler(_identityServiceMock.Object, _tokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_InvalidEmail_ReturnsFailure()
    {
        var command = new LoginCommand
        {
            Email = "invalid@example.com",
            Password = "Password123!"
        };

        _identityServiceMock.Setup(x => x.GetUserByEmailAsync(command.Email))
            .ReturnsAsync((IdentityUser<Guid>?)null);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid email or password.");
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsSuccess()
    {
        var command = new LoginCommand
        {
            Email = "test@example.com",
            Password = "Password123!"
        };

        var user = new IdentityUser<Guid>
        {
            Id = Guid.NewGuid(),
            Email = command.Email,
            UserName = "testuser"
        };

        _identityServiceMock.Setup(x => x.GetUserByEmailAsync(command.Email))
            .ReturnsAsync(user);
        _identityServiceMock.Setup(x => x.PasswordSignInAsync(user, command.Password, false, false))
            .ReturnsAsync(SignInResult.Success);
        _identityServiceMock.Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "User" });
        _tokenServiceMock.Setup(x => x.GenerateAccessTokenAsync(user, It.IsAny<IList<string>>()))
            .ReturnsAsync("access_token");
        _tokenServiceMock.Setup(x => x.GenerateRefreshTokenAsync(null))
            .ReturnsAsync(new SCADA.System.Domain.Entities.RefreshToken
            {
                Token = "refresh_token",
                Expires = DateTime.UtcNow.AddDays(7)
            });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.AccessToken.Should().Be("access_token");
        result.Value.RefreshToken.Should().Be("refresh_token");
    }
}
