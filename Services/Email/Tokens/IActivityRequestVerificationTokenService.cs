namespace ProjetCitoyens.Services.Email.Tokens;

public interface IActivityRequestVerificationTokenService
{
    string CreateToken(
        int activityRequestId,
        string email);

    bool TryValidateToken(
        string token,
        out ActivityRequestVerificationToken? payload);
}