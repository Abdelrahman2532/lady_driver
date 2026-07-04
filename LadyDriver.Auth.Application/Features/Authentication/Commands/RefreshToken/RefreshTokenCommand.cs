using LadyDriver.Auth.Application.Features.Authentication.Models;
using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.RefreshToken;

public record RefreshTokenCommand(
    string RefreshToken
) : IRequest<LoginResponse>;
