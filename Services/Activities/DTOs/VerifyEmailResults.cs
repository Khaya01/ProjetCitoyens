namespace ProjetCitoyens.Services.Activities.DTOs;

public sealed class VerifyEmailResult
{
    public bool Success { get; init; }

    public bool AlreadyVerified { get; init; }

    public string Message { get; init; } = string.Empty;
}