using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.Register;

public record RegisterCommand(
    string PhoneNumber,
    string NationalId,
    string Email,
    string Password
) : IRequest<bool>;