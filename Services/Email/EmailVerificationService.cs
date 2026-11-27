using ProjetCitoyens.Services.Email;
using ProjetCitoyens.Services.Email.Tokens;

namespace ProjetCitoyens.Services.Email;

public sealed class EmailVerificationService
    : IEmailVerificationService
{
    private readonly IConfiguration _configuration;
    private readonly IActivityRequestVerificationTokenService _tokenService;

    public EmailVerificationService(
        IConfiguration configuration,
        IActivityRequestVerificationTokenService tokenService)
    {
        _configuration = configuration;
        _tokenService = tokenService;
    }

    public string CreateVerificationUrl(int activityRequestId, string email)
{
    var token = _tokenService.CreateToken(
        activityRequestId,
        email);

    var frontendUrl = _configuration["Frontend:BaseUrl"]
        ?.TrimEnd('/');

    if (string.IsNullOrWhiteSpace(frontendUrl) ||
        !Uri.TryCreate(frontendUrl, UriKind.Absolute, out var baseUri) ||
        (baseUri.Scheme != Uri.UriSchemeHttp &&
         baseUri.Scheme != Uri.UriSchemeHttps))
    {
        throw new InvalidOperationException(
            "Frontend:BaseUrl is missing or invalid.");
    }

    return $"{frontendUrl}/verify-email?token={Uri.EscapeDataString(token)}";
}

    public bool TryValidateToken(
    string token,
    out ActivityRequestVerificationToken? payload)
{
    return _tokenService.TryValidateToken(
        token,
        out payload);
}
}