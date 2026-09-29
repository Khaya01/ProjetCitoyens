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
        string motsDePasse,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(identifiant) ||
            string.IsNullOrWhiteSpace(motsDePasse))
        {
            return new AuthResult(false, "Identifiant et mot de passe requis.");
        }

        var utilisateur = await _db.Utilisateurs
            .FirstOrDefaultAsync(
                u => u.Identifiant == identifiant.Trim(),
                cancellationToken);

        if (utilisateur is null)
        {
            return new AuthResult(false, "Identifiant ou mot de passe invalide.");
        }

        bool motsDePasseValide = BCrypt.Net.BCrypt.Verify(
            motsDePasse,
            utilisateur.MotDePasseHash);

        if (!motsDePasseValide)
        {
            return new AuthResult(false, "Identifiant ou mot de passe invalide.");
        }

        return new AuthResult(true, Utilisateur: utilisateur);
    }
}