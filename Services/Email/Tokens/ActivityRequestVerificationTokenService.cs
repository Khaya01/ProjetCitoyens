using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using ProjetCitoyens.Services.Email.Tokens;

namespace ProjetCitoyens.Services.Email.Tokens;

public sealed class ActivityRequestVerificationTokenService
    : IActivityRequestVerificationTokenService
{
    private static readonly TimeSpan TokenLifetime =
        TimeSpan.FromHours(24);

    private readonly ITimeLimitedDataProtector _protector;

    public ActivityRequestVerificationTokenService(
        IDataProtectionProvider dataProtectionProvider)
    {
        _protector = dataProtectionProvider
            .CreateProtector(
                "ProjetCitoyens.ActivityRequest.EmailVerification.v1")
            .ToTimeLimitedDataProtector();
    }

    public string CreateToken(
        int activityRequestId,
        string email)
    {
        var payload = new ActivityRequestVerificationToken(
            activityRequestId,
            NormalizeEmail(email));

        var json = JsonSerializer.Serialize(payload);

        return _protector.Protect(json, TokenLifetime);
    }

    public String CreateTokenForTesting(
        int activiteRequestID,
        string email)
        {
            var payLoad = new ActivityRequestVerificationToken(
                activiteRequestID,
                NormalizeEmail(email));
                
            return _protector.Protect(JsonSerializer.Serialize(payLoad), TokenLifetime);
        }
    

    public bool TryValidateToken(
        string token,
        out ActivityRequestVerificationToken? payload)
    {
        payload = null;

        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        try
        {
            var json = _protector.Unprotect(token);

            payload =
                JsonSerializer.Deserialize<
                    ActivityRequestVerificationToken>(json);

            return payload is not null &&
                   payload.ActivityRequestId > 0 &&
                   !string.IsNullOrWhiteSpace(payload.Email);
        }
        catch (CryptographicException)
        {
            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}