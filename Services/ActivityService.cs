using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Services;
using ProjetCitoyens.Models;
using ProjetCitoyens.Data;
using ProjetCitoyens.DTOs;

namespace ProjetCitoyens.Services;

public class ActivityService : IActivityRequestService
{
    private readonly AppDbContext _context;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly EmailVerificationService _emailService;

    public ActivityService(
        AppDbContext db,
        IEmailVerificationService verificationService,
        EmailVerificationService emailService)
    {
        _db = db;
        _verificationService = verificationService;
        _emailService = emailService;
    }

    public async Task<SubmitActivityRequestResult> SubmitAsync(
        SubmitActivityRequestCommand command,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = command.ActivityName.Trim();
        var normalizedEmail = command.Email.Trim().ToLowerInvariant();

        var nameExists = await _db.Activities
            .AnyAsync(
                x => x.Name == normalizedName,
                cancellationToken);

        var pendingNameExists = await _db.ActivityRequests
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
                    [nameof(ContactFormVM.ActivityName)] =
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

        _db.ActivityRequests.Add(request);
        await _db.SaveChangesAsync(cancellationToken);

        var verificationUrl =
            _verificationService.CreateVerificationUrl(request.Id);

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

    var request = await _db.ActivityRequests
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

    var activity = new Activity
    {
        SourceRequestId = request.Id,
        Name = request.ActivityName,
        Date = request.ActivityDate,
        Places = request.ActivityPlaces,
        Description = request.ActivityDescription,
        Image = request.ActivityImage,
        IsActive = true,
        CreatedAtUtc = DateTime.UtcNow
    };

    _db.Activities.Add(activity);

    request.Status = ActivityRequestStatus.Approved;
    request.ReviewedAtUtc = DateTime.UtcNow;
    request.ReviewedByUserId = adminUserId;

    await _db.SaveChangesAsync(cancellationToken);
    await transaction.CommitAsync(cancellationToken);

    await _emailService.SendActivityApprovedAsync(
        request.Email,
        request.ActivityName,
        cancellationToken);
}

public async Task RejectAsync(
    int requestId,
    string adminUserId,
    string reason,
    CancellationToken cancellationToken = default)
{
    var request = await _db.ActivityRequests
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

    await _emailService.SendActivityRejectedAsync(
        request.Email,
        request.ActivityName,
        request.RejectionReason,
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

    var request = await _db.ActivityRequests
        .SingleOrDefaultAsync(
            x => x.Id == requestId,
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

    await _emailService.SendAdminReviewNotificationAsync(
        request.Id,
        request.ActivityName,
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