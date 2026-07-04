using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.SendOtp;

public record SendOtpCommand(string PhoneNumber) : IRequest<bool>;
