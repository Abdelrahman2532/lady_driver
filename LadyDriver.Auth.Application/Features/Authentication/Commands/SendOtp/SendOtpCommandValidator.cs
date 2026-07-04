using FluentValidation;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.SendOtp;

public class SendOtpCommandValidator : AbstractValidator<SendOtpCommand>
{
    public SendOtpCommandValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Phone number is required.");

        RuleFor(x => x.PhoneNumber)
            .MinimumLength(8);

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20);
    }
}
