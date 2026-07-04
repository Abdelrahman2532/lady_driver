using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.Logout;

public record LogoutCommand(
    string RefreshToken
) : IRequest<bool>;
