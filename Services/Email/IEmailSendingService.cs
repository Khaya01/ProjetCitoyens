namespace ProjetCitoyens.Services.Email;

public interface IEmailSendingService
{       
    Task SendActivityCreationVerificationAsync(
        string email,
        string firstName,
        string verificationUrl,
        CancellationToken cancellationToken);

    Task SendInscriptionVerificationAsync(
        string email,
        string firstName,
        string activityName,
        string verificationUrl,
        CancellationToken cancellationToken);

    Task SendActivityReminderAsync(
        string email,
        string firstName,
        string activityName,
        DateTime activityDate,
        string activityLocation,
        string statusTitle,
        string details,
        CancellationToken cancellationToken);

    Task SendActivityStatusAsync(
        string email,
        string activityName,
        string statusTitle,
        string details,
        CancellationToken cancellationToken);
}