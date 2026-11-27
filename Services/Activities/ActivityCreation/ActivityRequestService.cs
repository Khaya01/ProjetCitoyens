using ProjetCitoyens.Models;
using ProjetCitoyens.Data;
using ProjetCitoyens.Services.Email;
using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Services.Activities.DTOs;
using ProjetCitoyens.Services.Activities.DTOs.Activity;
namespace ProjetCitoyens.Services.Activities.ActivityCreation;
public class ActivityRequestService : IActivityRequestService
{
    private readonly AppDbContext _db;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IEmailSendingService _emailService;
    private readonly SQLService _sqlService;
    private readonly IActivityFileStorageService _fileStorage;
    private readonly ILogger<ActivityRequestService> _logger;

    public ActivityRequestService(
        AppDbContext db,
        IEmailVerificationService verificationService,
        IEmailSendingService emailService,
        IActivityFileStorageService fileStorage,
        ILogger<ActivityRequestService> logger)
    {
        _db = db;
        _emailVerificationService = verificationService;
        _emailService = emailService;
        _sqlService = new SQLService(db);
        _fileStorage = fileStorage;
        _logger = logger;
    }

    public async Task<SubmitActivityRequestResult> SubmitAsync(
        SubmitActivityRequestCommandDTO command,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = command.ActivityName.Trim();
        var normalizedEmail = command.Email.Trim().ToLowerInvariant();

        var nameExists = await _sqlService.ActivityNameExistsAsync(normalizedName, cancellationToken);

        var pendingNameExists = await _sqlService.PendingRequestNameExistsAsync(normalizedName, cancellationToken);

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

            // Will be populated after the main image is saved.
            ActivityImage = string.Empty,

            Location = command.ActivityLocation?.Trim(),

            Latitude = command.Latitude,
            Longitude = command.Longitude,

            Status = ActivityRequestStatus.AwaitingEmailVerification.ToString(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.ActivityRequests.Add(request);
        await _db.SaveChangesAsync(cancellationToken);

        // Keep track of the files in case we need to clean up.
        List<ActivityRequestDocument>? documents = null;

        try
        {
            // Save the physical files.
            documents = await _fileStorage.SaveRequestFilesAsync(
                request.Id,
                command.ActivityImage,
                command.AdditionalDocuments,
                cancellationToken);

            // Add their metadata to the database.
            _db.ActivityRequestDocuments.AddRange(documents);

            // Store the main image path in the old ActivityImage property.
            request.ActivityImage = documents
                .Single(x => x.EstImagePrincipale)
                .CheminFichier;

            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erreur lors de l'enregistrement des fichiers de la demande {RequestId}.",
                request.Id);

            // 1. Delete the physical files.
            try
            {
                await _fileStorage.DeleteRequestFilesAsync(
                    request.Id,
                    CancellationToken.None);
            }
            catch (Exception cleanupException)
            {
                _logger.LogError(
                    cleanupException,
                    "Impossible de supprimer les fichiers de la demande {RequestId}.",
                    request.Id);
            }

            // 2. Remove any pending document entities from EF tracking.
            if (documents is not null)
                _db.ActivityRequestDocuments.RemoveRange(documents);

            // 3. Remove the incomplete request from the database.
            try
            {
                _db.ActivityRequests.Remove(request);
                await _db.SaveChangesAsync(CancellationToken.None);
            }
            catch (Exception cleanupException)
            {
                _logger.LogError(
                    cleanupException,
                    "Impossible de supprimer la demande incomplète {RequestId}.",
                    request.Id);
            }

            throw;
        }

        // Only send the verification email after the files and database records
        // have been successfully saved.
        var verificationUrl =
            _emailVerificationService.CreateVerificationUrl(request.Id, request.Email);

        await _emailService.SendActivityCreationVerificationAsync(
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

//     public async Task ApproveAsync(
//     int requestId,
//     string adminUserId,
//     CancellationToken cancellationToken = default)
// {
//     await using var transaction =
//         await _db.Database.BeginTransactionAsync(cancellationToken);

//     var request = await _db.ActivityRequests
//         .SingleOrDefaultAsync(
//             x => x.Id == requestId,
//             cancellationToken);

//     if (request is null)
//     {
//         throw new InvalidOperationException("Demande introuvable.");
//     }

//     if (request.Status != ActivityRequestStatus.AwaitingAdminApproval.ToString())
//     {
//         throw new InvalidOperationException(
//             "La demande n'est pas en attente d'approbation.");
//     }

//     var activity = new Activite
//     {
//         Titre = request.ActivityName,
//         DateHeure = request.ActivityDate,
//         CapaciteMax = request.ActivityPlaces,
//         //Lieu = request.ActivityLoation,
//         Description = request.ActivityDescription,
//         Image = request.ActivityImage,
//         //IsActive = true,
//         //CreatedAtUtc = DateTime.UtcNow
        
//         // Valeurs temporaires
//         Location = "À définir",
//         Latitude = 0,
//         Longitude = 0,
//         Statut = StatutActivite.Ouverte
//     };

//     _db.Activites.Add(activity);

//     request.Status = ActivityRequestStatus.Approved.ToString();
//     request.ReviewedAtUtc = DateTime.UtcNow;
//     request.ReviewedByUserId = adminUserId;

//     await _db.SaveChangesAsync(cancellationToken);
//     await transaction.CommitAsync(cancellationToken);

//     await _emailService.SendActivityStatusAsync(
//         request.Email,
//         request.ActivityName,
//         "Activité approuvée",
//         "Détails -Acceptée -> à linker au message fait par l'admin qui review",
//         cancellationToken);
// }

// public async Task RejectAsync(
//     int requestId,
//     string adminUserId,
//     string reason,
//     CancellationToken cancellationToken = default)
// {
//     var request = await _db.ActivityRequests
//         .SingleOrDefaultAsync(
//             x => x.Id == requestId,
//             cancellationToken);

//     if (request is null)
//     {
//         throw new InvalidOperationException("Demande introuvable.");
//     }

//     if (request.Status != ActivityRequestStatus.AwaitingAdminApproval.ToString())
//     {
//         throw new InvalidOperationException(
//             "La demande n'est pas en attente d'approbation.");
//     }

//     request.Status = ActivityRequestStatus.Rejected.ToString();
//     request.RejectionReason = reason.Trim();
//     request.ReviewedAtUtc = DateTime.UtcNow;
//     request.ReviewedByUserId = adminUserId;

//     await _db.SaveChangesAsync(cancellationToken);

//     await _emailService.SendActivityStatusAsync(
//         request.Email,
//         request.ActivityName,
//         "Activité refusée",
//         "Refusée (act-ser-deny) (a linker)",
//         cancellationToken);
// }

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

    // Validate the token ONCE and retrieve the request ID.
    var tokenIsValid =
    _emailVerificationService.TryValidateToken(
        token,
        out var payload);

    if (!tokenIsValid || payload is null)
    {
        return new VerifyEmailResult
        {
            Success = false,
            Message = "Le lien de vérification est invalide ou expiré."
        };
    }

    var request = await _db.ActivityRequests
        .SingleOrDefaultAsync(
            x => x.Id == payload.ActivityRequestId,
            cancellationToken);

    if (request is null)
    {
        return new VerifyEmailResult
        {
            Success = false,
            Message = "La demande est introuvable."
        };
    }

    if (request.Status == ActivityRequestStatus.AwaitingAdminApproval.ToString())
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

    if (request.Status != ActivityRequestStatus.AwaitingEmailVerification.ToString())
    {
        return new VerifyEmailResult
        {
            Success = false,
            Message = "Cette demande ne peut plus être vérifiée."
        };
    }

    request.EmailVerified = true;
    request.EmailVerifiedAtUtc = DateTime.UtcNow;
    request.Status = ActivityRequestStatus.AwaitingAdminApproval.ToString();

    await _db.SaveChangesAsync(cancellationToken);

    await _emailService.SendActivityStatusAsync(
        request.Email,
        request.ActivityName,
        "Votre demande est en attente d'approbation",
        "Votre adresse courriel a été vérifiée. Votre demande sera examinée par un administrateur.",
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