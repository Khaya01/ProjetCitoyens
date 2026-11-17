
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ProjetCitoyens.Services.Email.Tokens;

public class InscriptionVerificationTokenService
    : IInscriptionVerificationTokenService
{
    private readonly IConfiguration _configuration;
    private readonly byte[] _secretKey;

    private const int ExpirationHours = 24;
    public InscriptionVerificationTokenService(
        IConfiguration configuration)
    {
        _configuration = configuration;

        var secret = _configuration[
            "EmailTokens:InscriptionSecret"
        ];

        if (string.IsNullOrWhiteSpace(secret))
        {
            throw new InvalidOperationException(
                "Inscription token secret is missing."
            );
        }

        _secretKey = Convert.FromBase64String(secret);

        if (_secretKey.Length < 32)
        {
            throw new InvalidOperationException(
                "Inscription token secret must contain at least 32 bytes."
            );
        }
    }

    // 1. CREATE TOKEN AND VERIFICATION URL

    public string CreateVerificationUrl(
        int inscriptionId,
        string email)
    {
        var tokenData = new InscriptionVerificationToken
        {
            InscriptionId = inscriptionId,
            Email = email,
            Expiration = DateTime.UtcNow.AddHours(
                ExpirationHours
            )
        };

        // Convert the object into JSON.
        string json = JsonSerializer.Serialize(tokenData);

        // Encode the JSON into Base64Url.
        string encodedPayload = Base64UrlEncode(
            Encoding.UTF8.GetBytes(json)
        );

        // Sign the encoded information.
        string signature = CreateSignature(encodedPayload);

        // Combine payload and signature.
        string token = $"{encodedPayload}.{signature}";

        // Get the frontend URL.
        string frontendUrl =
            _configuration["Frontend:BaseUrl"]
            ?? throw new InvalidOperationException(
                "Frontend:BaseUrl is missing."
            );

        return
            $"{frontendUrl.TrimEnd('/')}/verify-inscription?token={Uri.EscapeDataString(token)}";
    }

    // 2. VALIDATE TOKEN

    public bool TryValidateToken(
        string token,
        out InscriptionVerificationToken? payload)
    {
        payload = null;

        try
        {
            if (string.IsNullOrWhiteSpace(token))
                return false;

            // Separate payload and signature.
            string[] parts = token.Split('.');

            if (parts.Length != 2)
                return false;

            string encodedPayload = parts[0];
            string receivedSignature = parts[1];

            // Recreate the expected signature.
            string expectedSignature =
                CreateSignature(encodedPayload);

            byte[] receivedBytes =
                Base64UrlDecode(receivedSignature);

            byte[] expectedBytes =
                Base64UrlDecode(expectedSignature);

            // Compare signatures securely.
            if (!CryptographicOperations.FixedTimeEquals(
                receivedBytes,
                expectedBytes))
            {
                return false;
            }

            // Decode the original information.
            byte[] jsonBytes =
                Base64UrlDecode(encodedPayload);

            string json = Encoding.UTF8.GetString(jsonBytes);

            // Recreate the token object.
            payload = JsonSerializer.Deserialize
                <InscriptionVerificationToken>(json);

            if (payload is null)
                return false;

            // Validate the information.
            if (payload.InscriptionId <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(payload.Email))
                return false;

            // Check expiration.
            if (DateTime.UtcNow >= payload.Expiration)
            {
                payload = null;
                return false;
            }

            return true;
        }
        catch (Exception ex) when (
            ex is FormatException ||
            ex is JsonException ||
            ex is ArgumentException ||
            ex is CryptographicException)
        {
            payload = null;
            return false;
        }
    }

    // 3. GENERATE SIGNATURE

    private string CreateSignature(string payload)
    {
        using var hmac = new HMACSHA256(_secretKey);

        byte[] hash = hmac.ComputeHash(
            Encoding.UTF8.GetBytes(payload)
        );

        return Base64UrlEncode(hash);
    }

    // 4. BASE64 URL ENCODING

    private static string Base64UrlEncode(byte[] bytes)
    {
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    // 5. BASE64 URL DECODING

    private static byte[] Base64UrlDecode(string value)
    {
        string base64 = value
            .Replace('-', '+')
            .Replace('_', '/');

        switch (base64.Length % 4)
        {
            case 2:
                base64 += "==";
                break;

            case 3:
                base64 += "=";
                break;

            case 1:
                throw new FormatException(
                    "Invalid Base64Url string."
                );
        }

        return Convert.FromBase64String(base64);
    }
}
