using LadyDriver.Auth.Application.Interfaces;
using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.VerifyOtp;

public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, bool>
{
    private readonly IOtpRepository _otpRepository;

    public VerifyOtpCommandHandler(IOtpRepository otpRepository)
    {
        _otpRepository = otpRepository;
    }

    public async Task<bool> Handle(
        VerifyOtpCommand request,
        CancellationToken cancellationToken)
    {
        var otp = await _otpRepository.GetLatestByPhoneAsync(request.PhoneNumber);

        if (otp is null)
            return false;

        if (otp.IsExpired())
            return false;

        if (!otp.IsValidCode(request.Code))
            return false;

        otp.MarkAsUsed();

        await _otpRepository.SaveChangesAsync();

        return true;
    }
}