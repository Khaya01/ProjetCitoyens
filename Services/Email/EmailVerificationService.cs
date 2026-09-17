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

        var frontendUrl =
            _configuration["Frontend:BaseUrl"];

        return
            $"{frontendUrl}/verify-email?token={Uri.EscapeDataString(token)}";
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