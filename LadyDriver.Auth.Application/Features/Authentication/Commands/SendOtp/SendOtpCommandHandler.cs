using LadyDriver.Auth.Application.Interfaces;
using LadyDriver.Auth.Domain.Entities;
using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.SendOtp;

public class SendOtpCommandHandler : IRequestHandler<SendOtpCommand, bool>
{
    private readonly IOtpRepository _otpRepository;
    private readonly IOtpGenerator _otpGenerator;
    private readonly IWhatsAppService _whatsAppService;

    public SendOtpCommandHandler(
        IOtpRepository otpRepository,
        IOtpGenerator otpGenerator,
        IWhatsAppService whatsAppService)
    {
        _otpRepository = otpRepository;
        _otpGenerator = otpGenerator;
        _whatsAppService = whatsAppService;
    }

    public async Task<bool> Handle(
        SendOtpCommand request,
        CancellationToken cancellationToken)
    {
        // Generate OTP
        var code = _otpGenerator.Generate();

        // Create OTP Entity
        var otp = new Otp(
            request.PhoneNumber,
            code,
            DateTime.UtcNow.AddMinutes(5));

        // Save OTP
        await _otpRepository.AddAsync(otp);
        await _otpRepository.SaveChangesAsync();

        // Send OTP
        await _whatsAppService.SendOtpAsync(request.PhoneNumber, code);

        return true;
    }
}