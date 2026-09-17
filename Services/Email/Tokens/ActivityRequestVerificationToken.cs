namespace ProjetCitoyens.Services.Email.Tokens;

public sealed record ActivityRequestVerificationToken(
    int ActivityRequestId,
    string Email);