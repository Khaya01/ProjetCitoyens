namespace ProjetCitoyens.Services.Email;

public class EmailSendingService : IEmailSendingService
{
    public async Task SendEmailVerificationAsync(
        string email,
        string firstName,
        string verificationUrl,
        CancellationToken cancellationToken)
    {
        var subject = "Confirmation de votre adresse courriel";

        var body = $"""
            Bonjour {firstName},

            Merci d'avoir soumis une demande d'activité.

            Pour confirmer votre adresse courriel, veuillez cliquer sur le lien suivant :

            {verificationUrl}

            Si vous n'êtes pas à l'origine de cette demande, vous pouvez ignorer ce message.

            L'équipe Projet Citoyens
            """;

        await SendEmailAsync(
            email,
            subject,
            body,
            cancellationToken);
    }

    public async Task SendActivityStatusAsync(
        string email,
        string activityName,
        string statusTitle,
        string details,
        CancellationToken cancellationToken)
    {
        var subject = $"Mise à jour de votre demande d'activité - {activityName}";

        var body = $"""
            Bonjour,

            Votre demande concernant l'activité "{activityName}" a été traitée.

            Statut : {statusTitle}

            Informations :
            {details}

            Merci de votre participation.

            L'équipe Projet Citoyens
            """;

        await SendEmailAsync(
            email,
            subject,
            body,
            cancellationToken);
    }

    private async Task SendEmailAsync(
        string email,
        string subject,
        string body,
        CancellationToken cancellationToken){}
}