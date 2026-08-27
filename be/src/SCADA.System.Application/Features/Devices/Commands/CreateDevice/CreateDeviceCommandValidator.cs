using FluentValidation;

namespace SCADA.System.Application.Features.Devices.Commands.CreateDevice;

public class CreateDeviceCommandValidator : AbstractValidator<CreateDeviceCommand>
{
    public CreateDeviceCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters.");

        RuleFor(x => x.IpAddress)
            .NotEmpty().WithMessage("IP Address is required.")
            .Matches(@"^(\d{1,3}\.){3}\d{1,3}$").WithMessage("IP Address is not valid.");

        RuleFor(x => x.Port)
            .InclusiveBetween(1, 65535).WithMessage("Port must be between 1 and 65535.");

        RuleFor(x => x.PollingIntervalMs)
            .GreaterThan(0).WithMessage("Polling interval must be greater than 0.");
    }
}
