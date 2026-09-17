using ProjetCitoyens.Services.Email.Tokens;
namespace ProjetCitoyens.Services.Email;
public interface IEmailVerificationService
{
    string CreateVerificationUrl(
        int activityRequestId,
        string email);

    bool TryValidateToken(
        string token,
        out ActivityRequestVerificationToken? payload);
}