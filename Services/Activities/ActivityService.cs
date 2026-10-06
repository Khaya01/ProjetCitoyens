using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Services;
using ProjetCitoyens.Services.Activities;
using ProjetCitoyens.Models;
using ProjetCitoyens.Data;
using ProjetCitoyens.DTOs;
using ProjetCitoyens.Services.Email;

namespace ProjetCitoyens.Services.Activities;

public class ActivityService : IActivityRequestService
{
    private readonly AppDbContext _db;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IEmailSendingService _emailService;

    public ActivityService(
        AppDbContext db,
        IEmailVerificationService verificationService,
        IEmailSendingService emailService)
    {
        _db = db;
        _emailVerificationService = verificationService;
        _emailService = emailService;
    }

    public async Task<SubmitActivityRequestResult> SubmitAsync(
        SubmitActivityRequestCommand command,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = command.ActivityName.Trim();
        var normalizedEmail = command.Email.Trim().ToLowerInvariant();

        var nameExists = await _db.Activites
            .AnyAsync(
                x => x.Titre == normalizedName,
                cancellationToken);

        var pendingNameExists = await _db.ActivityRequest
            .AnyAsync(
                x => x.ActivityName == normalizedName &&
                     x.Status != ActivityRequestStatus.Rejected &&
                     x.Status != ActivityRequestStatus.Expired,
                cancellationToken);

        if (nameExists || pendingNameExists)
        {
            return new SubmitActivityRequestResult
            {
                Errors = new Dictionary<string, List<string>>
                {
                    ["ActivityName"] =
                    [
                        "Une activité ou une demande porte déjà ce nom."
                    ]
                }
            };
        }

        var request = new ActivityRequest
        {
            UserName = command.UserName.Trim(),
            UserFirstName = command.UserFirstName.Trim(),
            Email = normalizedEmail,

            ActivityName = normalizedName,
            ActivityDate = command.ActivityDate,
            ActivityPlaces = command.ActivityPlaces,
            ActivityDescription = command.ActivityDescription.Trim(),
            ActivityImage = command.ActivityImage.Trim(),

            Status = ActivityRequestStatus.AwaitingEmailVerification,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.ActivityRequest.Add(request);
        await _db.SaveChangesAsync(cancellationToken);

        var verificationUrl =
            _emailVerificationService.CreateVerificationUrl(request.Id, request.Email);

        await _emailService.SendEmailVerificationAsync(
            request.Email,
            request.UserFirstName,
            verificationUrl,
            cancellationToken);

        return new SubmitActivityRequestResult
        {
            Success = true,
            RequestId = request.Id
        };
    }

    public async Task ApproveAsync(
    int requestId,
    string adminUserId,
    CancellationToken cancellationToken = default)
{
    await using var transaction =
        await _db.Database.BeginTransactionAsync(cancellationToken);

    var request = await _db.ActivityRequest
        .SingleOrDefaultAsync(
            x => x.Id == requestId,
            cancellationToken);

    if (request is null)
    {
        throw new InvalidOperationException("Demande introuvable.");
    }

    if (request.Status != ActivityRequestStatus.AwaitingAdminApproval)
    {
        throw new InvalidOperationException(
            "La demande n'est pas en attente d'approbation.");
    }

    var activity = new Activite
    {
        Titre = request.ActivityName,
        DateHeure = request.ActivityDate,
        CapaciteMax = request.ActivityPlaces,
        //Lieu = request.ActivityLoation,
        Description = request.ActivityDescription,
        Image = request.ActivityImage,
        //IsActive = true,
        //CreatedAtUtc = DateTime.UtcNow
        
        // Valeurs temporaires
        Location = "À définir",
        Latitude = 0,
        Longitude = 0,
        Statut = StatutActivite.Ouverte
    };

    _db.Activites.Add(activity);

    request.Status = ActivityRequestStatus.Approved;
    request.ReviewedAtUtc = DateTime.UtcNow;
    request.ReviewedByUserId = adminUserId;

    await _db.SaveChangesAsync(cancellationToken);
    await transaction.CommitAsync(cancellationToken);

    await _emailService.SendActivityStatusAsync(
        request.Email,
        request.ActivityName,
        "Activité approuvée",
        "Détails -Acceptée -> à linker au message fait par l'admin qui review",
        cancellationToken);
}

public async Task RejectAsync(
    int requestId,
    string adminUserId,
    string reason,
    CancellationToken cancellationToken = default)
{
    var request = await _db.ActivityRequest
        .SingleOrDefaultAsync(
            x => x.Id == requestId,
            cancellationToken);

    if (request is null)
    {
        throw new InvalidOperationException("Demande introuvable.");
    }

    if (request.Status != ActivityRequestStatus.AwaitingAdminApproval)
    {
        throw new InvalidOperationException(
            "La demande n'est pas en attente d'approbation.");
    }

    request.Status = ActivityRequestStatus.Rejected;
    request.RejectionReason = reason.Trim();
    request.ReviewedAtUtc = DateTime.UtcNow;
    request.ReviewedByUserId = adminUserId;

    await _db.SaveChangesAsync(cancellationToken);

    await _emailService.SendActivityStatusAsync(
        request.Email,
        request.ActivityName,
        "Activité refusée",
        "Refusée (act-ser-deny) (a linker)",
        cancellationToken);
}


public async Task<VerifyEmailResult> VerifyEmailAsync(
    string token,
    CancellationToken cancellationToken = default)
{
    if (string.IsNullOrWhiteSpace(token))
    {
        return new VerifyEmailResult
        {
            Success = false,
            Message = "Le lien de vérification est invalide."
        };
    }

    var tokenIsValid =
        _emailVerificationService.TryValidateToken(
            token,
            out var requestId);

    if (!tokenIsValid)
    {
        return new VerifyEmailResult
        {
            Success = false,
            Message = "Le lien de vérification est invalide ou expiré."
        };
    }

if (!_emailVerificationService.TryValidateToken(
    token,
    out var payload))
{
    return new VerifyEmailResult
    {
        Success = false,
        Message = "Le lien de vérification est invalide ou expiré."
    };
}

var request = await _db.ActivityRequest
    .SingleOrDefaultAsync(
        x => x.Id == payload!.ActivityRequestId,
        cancellationToken);

    if (request is null)
    {
        return new VerifyEmailResult
        {
            Success = false,
            Message = "La demande est introuvable."
        };
    }

    if (request.Status ==
        ActivityRequestStatus.AwaitingAdminApproval)
    {
        return new VerifyEmailResult
        {
            Success = true,
            AlreadyVerified = true,
            Message =
                "Votre adresse courriel a déjà été vérifiée. " +
                "Votre demande est en attente d'approbation."
        };
    }

    if (request.Status !=
        ActivityRequestStatus.AwaitingEmailVerification)
    {
        return new VerifyEmailResult
        {
            Success = false,
            Message = "Cette demande ne peut plus être vérifiée."
        };
    }

    request.EmailVerified = true;
    request.EmailVerifiedAtUtc = DateTime.UtcNow;

    request.Status =
        ActivityRequestStatus.AwaitingAdminApproval;

    await _db.SaveChangesAsync(cancellationToken);

    await _emailService.SendActivityStatusAsync(
        request.Email,
        request.ActivityName,
        "Statut du titre = ?? 271-act-ser",
        "Details des choses",
        cancellationToken);

    return new VerifyEmailResult
    {
        Success = true,
        Message =
            "Votre adresse courriel a été vérifiée. " +
            "Votre demande sera maintenant examinée par un administrateur."
    };
}

}