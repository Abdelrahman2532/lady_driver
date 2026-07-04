using LadyDriver.Auth.Application.Features.Authentication.Commands.Login;
using LadyDriver.Auth.Application.Features.Authentication.Commands.Logout;
using LadyDriver.Auth.Application.Features.Authentication.Commands.RefreshToken;
using LadyDriver.Auth.Application.Features.Authentication.Commands.Register;
using LadyDriver.Auth.Application.Features.Authentication.Commands.SendOtp;
using LadyDriver.Auth.Application.Features.Authentication.Commands.VerifyOtp;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LadyDriver.Auth.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("send-otp")]
    public async Task<IActionResult> SendOtp([FromBody] SendOtpCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "Failed to send OTP."
            });
        }

        return Ok(new
        {
            Success = true,
            Message = "OTP sent successfully."
        });
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "Invalid or expired OTP."
            });
        }

        return Ok(new
        {
            Success = true,
            Message = "OTP verified successfully."
        });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "Registration failed."
            });
        }

        return Ok(new
        {
            Success = true,
            Message = "Registration completed successfully."
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        var result = await _mediator.Send(command);

        if (result == null)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "Invalid phone number or password."
            });
        }

        return Ok(new
        {
            Success = true,
            AccessToken = result.AccessToken,
            RefreshToken = result.RefreshToken
        });
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command)
    {
        var result = await _mediator.Send(command);

        if (result == null)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "Invalid or expired refresh token."
            });
        }

        return Ok(new
        {
            Success = true,
            AccessToken = result.AccessToken,
            RefreshToken = result.RefreshToken
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "Logout failed."
            });
        }

        return Ok(new
        {
            Success = true,
            Message = "Logged out successfully."
        });
    }
}