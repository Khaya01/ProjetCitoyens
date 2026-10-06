using ProjetCitoyens.Models;

namespace ProjetCitoyens.Services.Auth;

public interface IAuthService
{
    Task<AuthResult> LoginAsync(
        string identifiant,
        string motDePasse,
        CancellationToken cancellationToken = default);
}
