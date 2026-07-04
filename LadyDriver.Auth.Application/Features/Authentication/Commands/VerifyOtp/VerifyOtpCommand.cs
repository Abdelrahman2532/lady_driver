using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.VerifyOtp;

public record VerifyOtpCommand(
    string PhoneNumber,
    string Code
) : IRequest<bool>;