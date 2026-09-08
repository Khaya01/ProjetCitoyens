namespace ProjetCitoyens.Services;

public interface IEmailVerificationService
{
    string CreateToken(int requestId);

    bool TryValidateToken(
        string token,
        out int requestId);
}