namespace ProjetCitoyens.Services.Email;

public interface IEmailSendingService
{
    Task SendEmailVerificationAsync(
        string email,
        string firstName,
        string verificationUrl,
        CancellationToken cancellationToken);

    Task SendActivityStatusAsync(
        string email,
        string activityName,
        string statusTitle,
        string details,
        CancellationToken cancellationToken);
}