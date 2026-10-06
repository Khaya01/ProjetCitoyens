using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Data;

namespace ProjetCitoyens.Services.Auth;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AuthResult> LoginAsync(
        string identifiant,
        string motDePasse,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(identifiant) ||
            string.IsNullOrWhiteSpace(motDePasse))
        {
            return new AuthResult(
                false,
                "Identifiant et mot de passe requis.");
        }

        var utilisateur = await _db.Utilisateurs
            .FirstOrDefaultAsync(
                u => u.Identifiant == identifiant.Trim(),
                cancellationToken);

        if (utilisateur is null ||
            !BCrypt.Net.BCrypt.Verify(
                motDePasse,
                utilisateur.MotDePasseHash))
        {
            return new AuthResult(
                false,
                "Identifiant ou mot de passe invalide.");
        }

        return new AuthResult(
            true,
            Utilisateur: utilisateur);
    }
}