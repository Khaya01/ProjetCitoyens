using ProjetCitoyens.Models;

namespace ProjetCitoyens.Services.Auth;

public record AuthResult(
    bool Success,
    string? ErrorMessage = null,
    Utilisateur? Utilisateur = null);