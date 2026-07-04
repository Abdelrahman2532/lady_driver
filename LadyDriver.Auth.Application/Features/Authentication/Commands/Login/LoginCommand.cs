using LadyDriver.Auth.Application.Features.Authentication.Models;
using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.Login;

public record LoginCommand(
    string PhoneNumber,
    string Password
) : IRequest<LoginResponse?>;