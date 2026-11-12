using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MailKit;
namespace ProjetCitoyens.Services.Email;

public class EmailSendingService : IEmailSendingService
{
    private readonly IConfiguration _configuration;
    public EmailSendingService(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public async Task SendActivityCreationVerificationAsync(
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
public async Task SendActivityReminderAsync(
    string email,
    string firstName,
    string activityName,
    DateTime activityDate,
    string activityLocation,
    string statusTitle,
    string details,
    CancellationToken cancellationToken)
{
    var subject = $"Mise à jour de votre activité : {activityName}";

    var body = $"""
        Bonjour {firstName},

        Nous souhaitons vous informer d'une mise à jour concernant votre activité "{activityName}".

        Nouveau statut : {statusTitle}

        Date de l'activité : {activityDate:dd/MM/yyyy à HH:mm}
        Lieu : {activityLocation}

        Informations supplémentaires :
        {details}

        Pour toute question, veuillez communiquer avec l'équipe Projet Citoyens.

        L'équipe Projet Citoyens
        """;

    await SendEmailAsync(
        email,
        subject,
        body,
        cancellationToken);
}

public async Task SendInscriptionVerificationAsync(
    string email,
    string firstName,
    string activityName,
    string verificationUrl,
    CancellationToken cancellationToken)
{
    var subject = "Confirmation de votre inscription à une activité";

    var body = $"""
        Bonjour {firstName},

        Merci de vous être inscrit à {activityName} !

        Votre demande d'inscription a bien été reçue.

        Pour confirmer votre adresse courriel et valider votre inscription,
        veuillez cliquer sur le lien suivant :

        {verificationUrl}

        Si vous n'êtes pas à l'origine de cette inscription,
        vous pouvez ignorer ce message.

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
        CancellationToken cancellationToken)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(
            _configuration["Email:FromName"],
            _configuration["Email:FromEmail"]
        ));

        message.To.Add(MailboxAddress.Parse(email));

        message.Subject = subject;

        message.Body = new TextPart("plain")
        {
            Text = body
        };

        using var smtp = new SmtpClient();

        var host = _configuration["Email:Host"];
        var port = _configuration.GetValue<int>("Email:Port");
        var username = _configuration["Email:Username"];
        var password = _configuration["Email:Password"];

        await smtp.ConnectAsync(
            host,
            port,
            SecureSocketOptions.Auto,
            cancellationToken
        );
        Console.WriteLine($"SMTP Host: {host}");
Console.WriteLine($"SMTP Port: {port}");
Console.WriteLine($"SMTP Username loaded: {!string.IsNullOrWhiteSpace(username)}");
Console.WriteLine($"SMTP Password loaded: {!string.IsNullOrWhiteSpace(password)}");
        await smtp.AuthenticateAsync(
            username,
            password,
            cancellationToken
        );

        await smtp.SendAsync(message, cancellationToken);

        await smtp.DisconnectAsync(
            true,
            cancellationToken
        );
    }
}