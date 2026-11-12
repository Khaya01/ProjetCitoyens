
namespace ProjetCitoyens.Services.Email.Tokens;

public interface IInscriptionVerificationTokenService
{
    string CreateVerificationUrl(
        int inscriptionId,
        string email
    );

    bool TryValidateToken(
        string token,
        out InscriptionVerificationToken? payload
    );
}
