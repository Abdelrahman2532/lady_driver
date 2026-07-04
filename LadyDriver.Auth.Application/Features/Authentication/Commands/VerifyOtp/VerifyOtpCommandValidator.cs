using FluentValidation;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.VerifyOtp;

public class VerifyOtpCommandValidator : AbstractValidator<VerifyOtpCommand>
{
    public VerifyOtpCommandValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Phone number is required.");

        RuleFor(x => x.PhoneNumber)
            .MinimumLength(8);

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20);

        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage("OTP code is required.");

        RuleFor(x => x.Code)
            .Length(6)
            .WithMessage("OTP must be 6 digits.");
    }
}