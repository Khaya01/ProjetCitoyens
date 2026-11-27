
using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Data;
using ProjetCitoyens.Models;
using ProjetCitoyens.Services.Email;

namespace ProjetCitoyens.Services;

public class ActivityReminderService
{
    private readonly AppDbContext _db;
    private readonly IEmailSendingService _emailService;
    private readonly ILogger<ActivityReminderService> _logger;

    public ActivityReminderService(
        AppDbContext db,
        IEmailSendingService emailService,
        ILogger<ActivityReminderService> logger)
    {
        _db = db;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task ProcessRemindersAsync(
        CancellationToken cancellationToken = default)
    {
        DateTime now = DateTime.Now;
        DateTime limit = now.AddHours(24);

        // Find confirmed inscriptions whose activity
        // starts within the next 24 hours.
        var inscriptions = await _db.Inscriptions
            .Include(i => i.IdActiviteNavigation)
            .Include(i => i.IdCitoyenNavigation)
            .Include(i => i.ParticipantInscriptions)
            .Where(i =>
                i.Statut == StatutInscription.Confirmee.ToString() &&
                !i.RappelEnvoye &&
                i.IdActiviteNavigation.DateHeure > now &&
                i.IdActiviteNavigation.DateHeure <= limit)
            .ToListAsync(cancellationToken);

        _logger.LogInformation(
            "{Count} inscriptions found for activity reminders.",
            inscriptions.Count);

        foreach (var inscription in inscriptions)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var citoyen = inscription.IdCitoyenNavigation;
            var activite = inscription.IdActiviteNavigation;

            // Skip inscriptions without a valid recipient email.
            if (citoyen == null ||
                string.IsNullOrWhiteSpace(citoyen.Courriel))
            {
                _logger.LogWarning(
                    "Inscription {InscriptionId} has no email address.",
                    inscription.Id);

                // Mark as processed because there is no recipient.
                inscription.RappelEnvoye = true;

                await _db.SaveChangesAsync(cancellationToken);
                continue;
            }

            try
            {
                // Build the additional participants list.
                var participants = inscription.ParticipantInscriptions
                    .Select(p => $"{p.Prenom} {p.Nom}")
                    .ToList();

                // Send the reminder email.
                await _emailService.SendActivityReminderAsync(
                    citoyen.Courriel,
                    citoyen.Prenom,
                    activite.Titre,
                    activite.DateHeure,
                    activite.Location,
                    participants,
                    cancellationToken);

                // Only mark as sent after successful SMTP delivery.
                inscription.RappelEnvoye = true;

                await _db.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Reminder sent for inscription {InscriptionId} ({Email}).",
                    inscription.Id,
                    citoyen.Courriel);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to send reminder for inscription {InscriptionId}.",
                    inscription.Id);

                // RappelEnvoye stays false.
                // The next worker execution will retry.
            }
        }
    }
}
