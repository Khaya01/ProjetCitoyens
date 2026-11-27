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

        var safeName = System.Net.WebUtility.HtmlEncode(firstName);
        var safeUrl = System.Net.WebUtility.HtmlEncode(verificationUrl);

        var body = $"""
            Bonjour {firstName},

            Merci d'avoir soumis une demande d'activité.

            Pour confirmer votre adresse courriel, veuillez utiliser le lien suivant :

            {verificationUrl}

            Si vous n'êtes pas à l'origine de cette demande, vous pouvez ignorer ce message.

            L'équipe Projet Citoyens
            """;

        var htmlBody = $"""
            <!DOCTYPE html>
            <html>
            <body style="font-family: Arial, sans-serif; color: #333;">
                <div style="max-width: 600px; margin: auto; padding: 20px;">

                    <h2>Projet Citoyens</h2>

                    <p>Bonjour {safeName},</p>

                    <p>
                        Merci d'avoir soumis une demande d'activité.
                    </p>

                    <p>
                        Pour confirmer votre adresse courriel,
                        veuillez cliquer sur le bouton suivant :
                    </p>

                    <p>
                        <a href="{safeUrl}"
                        style="display: inline-block;
                                padding: 12px 20px;
                                background-color: #0d6efd;
                                color: white;
                                text-decoration: none;
                                border-radius: 5px;">
                            Confirmer mon adresse courriel
                        </a>
                    </p>

                    <p>
                        Si le bouton ne fonctionne pas,
                        copiez ce lien dans votre navigateur :
                    </p>

                    <p>
                        <a href="{safeUrl}">{safeUrl}</a>
                    </p>

                    <p>
                        Si vous n'êtes pas à l'origine de cette demande,
                        vous pouvez ignorer ce message.
                    </p>

                    <p>L'équipe Projet Citoyens</p>

                </div>
            </body>
            </html>
            """;

        await SendEmailAsync(
            email,
            subject,
            body,
            cancellationToken,
            htmlBody);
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


public async Task SendActivityReminderAsync(
    string email,
    string firstName,
    string activityName,
    DateTime activityDate,
    string activityLocation,
    IEnumerable<string> participants,
    CancellationToken cancellationToken)
{
    var subject = $"Rappel : {activityName} commence dans 24 heures";

    var safeName = System.Net.WebUtility.HtmlEncode(firstName);
    var safeActivity = System.Net.WebUtility.HtmlEncode(activityName);
    var safeLocation = System.Net.WebUtility.HtmlEncode(activityLocation);

    var participantList = participants.ToList();

    string participantText = participantList.Count > 0
        ? string.Join("\n", participantList.Select(p => "- " + p))
        : "Aucun participant supplémentaire.";

    string participantHtml = participantList.Count > 0
        ? "<ul>" + string.Join("",
            participantList.Select(p =>
                $"<li>{System.Net.WebUtility.HtmlEncode(p)}</li>"))
            + "</ul>"
        : "<p>Aucun participant supplémentaire.</p>";

    var body = $"""
        Bonjour {firstName},

        Petit rappel : votre activité "{activityName}" commence dans 24 heures !

        Date : {activityDate:dd/MM/yyyy à HH:mm}
        Lieu : {activityLocation}

        Participants supplémentaires :
        {participantText}

        Nous avons hâte de vous retrouver !

        L'équipe Projet Citoyens
        """;

    var htmlBody = $"""
        <!DOCTYPE html>
        <html>
        <body style="font-family: Arial, sans-serif; color: #333;">
            <div style="max-width: 600px; margin: auto; padding: 20px;">
                <h2>Projet Citoyens</h2>

                <p>Bonjour {safeName},</p>

                <p>
                    Petit rappel : votre activité
                    <strong>{safeActivity}</strong>
                    commence dans 24 heures !
                </p>

                <p>
                    <strong>Date :</strong>
                    {activityDate:dd/MM/yyyy à HH:mm}<br/>
                    <strong>Lieu :</strong> {safeLocation}
                </p>

                <h3>Participants supplémentaires</h3>
                {participantHtml}

                <p>Nous avons hâte de vous retrouver !</p>

                <p>L'équipe Projet Citoyens</p>
            </div>
        </body>
        </html>
        """;

    await SendEmailAsync(
        email,
        subject,
        body,
        cancellationToken,
        htmlBody);
}


public async Task SendInscriptionVerificationAsync(
    string email,
    string firstName,
    string activityName,
    string verificationUrl,
    CancellationToken cancellationToken)
{
    var subject = "Confirmation de votre inscription à une activité";

    var safeName = System.Net.WebUtility.HtmlEncode(firstName);
    var safeActivity = System.Net.WebUtility.HtmlEncode(activityName);
    var safeUrl = System.Net.WebUtility.HtmlEncode(verificationUrl);

    var body = $"""
        Bonjour {firstName},

        Merci de vous être inscrit à {activityName} !

        Votre demande d'inscription a bien été reçue.

        Pour confirmer votre adresse courriel et valider votre inscription,
        veuillez utiliser le lien suivant :

        {verificationUrl}

        Si vous n'êtes pas à l'origine de cette inscription,
        vous pouvez ignorer ce message.

        Merci de votre participation.

        L'équipe Projet Citoyens
        """;

    var htmlBody = $"""
        <!DOCTYPE html>
        <html>
        <body style="font-family: Arial, sans-serif; color: #333;">
            <div style="max-width: 600px; margin: auto; padding: 20px;">
                <h2>Projet Citoyens</h2>

                <p>Bonjour {safeName},</p>

                <p>Merci de vous être inscrit à <strong>{safeActivity}</strong> !</p>

                <p>Votre demande d'inscription a bien été reçue.</p>

                <p>Pour confirmer votre adresse courriel et valider votre inscription :</p>

                <p>
                    <a href="{safeUrl}"
                       style="display: inline-block; padding: 12px 20px;
                              background-color: #0d6efd; color: white;
                              text-decoration: none; border-radius: 5px;">
                        Confirmer mon inscription
                    </a>
                </p>

                <p>Si le bouton ne fonctionne pas, copiez ce lien dans votre navigateur :</p>

                <p><a href="{safeUrl}">{safeUrl}</a></p>

                <p>Si vous n'êtes pas à l'origine de cette inscription,
                vous pouvez ignorer ce message.</p>

                <p>Merci de votre participation.<br/>
                L'équipe Projet Citoyens</p>
            </div>
        </body>
        </html>
        """;

    await SendEmailAsync(
        email,
        subject,
        body,
        cancellationToken,
        htmlBody);
}




    
private async Task SendEmailAsync(
    string email,
    string subject,
    string body,
    CancellationToken cancellationToken,    
    string? htmlBody = null)
{
    var message = new MimeMessage();

    message.From.Add(new MailboxAddress(
        _configuration["Email:FromName"],
        _configuration["Email:FromEmail"]
    ));

    message.To.Add(MailboxAddress.Parse(email));
    message.Subject = subject;

    var bodyBuilder = new BodyBuilder
    {
        TextBody = body,
        HtmlBody = htmlBody ?? System.Net.WebUtility.HtmlEncode(body)
        .Replace("\n", "<br>")
    };

    message.Body = bodyBuilder.ToMessageBody();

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