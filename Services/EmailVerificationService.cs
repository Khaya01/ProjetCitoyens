using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;

namespace ProjetCitoyens.Services;

public class EmailVerificationService : IEmailVerificationService
{
    private readonly ITimeLimitedDataProtector _protector;

    public EmailVerificationService(
        IDataProtectionProvider dataProtectionProvider)
    {
        _protector = dataProtectionProvider
            .CreateProtector("ActivityRequest.EmailVerification.v1")
            .ToTimeLimitedDataProtector();
    }

    public string CreateToken(int requestId)
    {
        return _protector.Protect(
            requestId.ToString(),
            TimeSpan.FromHours(24));
    }

    public bool TryValidateToken(
        string token,
        out int requestId)
    {
        requestId = 0;

        try
        {
            var value = _protector.Unprotect(token);

            return int.TryParse(value, out requestId);
        }
        catch (CryptographicException)
        {
            return false;
        }
    }
}