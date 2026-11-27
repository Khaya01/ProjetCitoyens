using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Data;
using ProjetCitoyens.Models;

namespace ProjetCitoyens.Services.Activities;

public interface IActivityApprovalService
{
    Task<List<ActivityRequest>> GetPendingAsync();
    Task<(bool Success, string Message)> ApproveAsync(int requestId, string reviewer);
    Task<(bool Success, string Message)> RejectAsync(int requestId, string reviewer, string? reason);
}

public class ActivityApprovalService : IActivityApprovalService
{
    private readonly AppDbContext _db;
    public ActivityApprovalService(AppDbContext db) => _db = db;

    // Demandes dont le courriel est vérifié et qui attendent une décision
    public Task<List<ActivityRequest>> GetPendingAsync() =>
        _db.ActivityRequests
            .Where(r => r.Status == ActivityRequestStatus.AwaitingAdminApproval.ToString())
            .OrderBy(r => r.CreatedAtUtc)
            .ToListAsync();

    public async Task<(bool Success, string Message)> ApproveAsync(int requestId, string reviewer)
    {
        var request = await _db.ActivityRequests.FirstOrDefaultAsync(r => r.Id == requestId);
        if (request is null)
            return (false, "Demande introuvable.");

        // Protège contre un double traitement (deux modérateurs en même temps)
        if (request.Status != ActivityRequestStatus.AwaitingAdminApproval.ToString())
            return (false, "Cette demande a déjà été traitée.");

        if (await _db.Activites.AnyAsync(a => a.Titre == request.ActivityName))
            return (false, "Une activité porte déjà ce nom.");

        // La demande approuvée devient une vraie activité, ouverte aux inscriptions
        var activite = new Activite
        {
            Titre = request.ActivityName,
            Description = request.ActivityDescription,
            DateHeure = request.ActivityDate,
            Location = request.Location ?? string.Empty,
            CapaciteMax = request.ActivityPlaces,
            Statut = StatutActivite.Ouverte,
            Image = request.ActivityImage,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };
        _db.Activites.Add(activite);

        // Traçabilité exigée par la matrice RBAC : qui, quand
        request.Status = ActivityRequestStatus.Approved.ToString();
        request.ReviewedByUserId = reviewer;
        request.ReviewedAtUtc = DateTime.UtcNow;

        // Un seul SaveChanges : l'activité et le statut sont enregistrés ensemble ou pas du tout
        await _db.SaveChangesAsync();
        return (true, "Demande approuvée. L'activité est maintenant publiée.");
    }

    public async Task<(bool Success, string Message)> RejectAsync(int requestId, string reviewer, string? reason)
    {
        var request = await _db.ActivityRequests.FirstOrDefaultAsync(r => r.Id == requestId);
        if (request is null)
            return (false, "Demande introuvable.");

        if (request.Status != ActivityRequestStatus.AwaitingAdminApproval.ToString())
            return (false, "Cette demande a déjà été traitée.");

        request.Status = ActivityRequestStatus.Rejected.ToString();
        request.RejectionReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        request.ReviewedByUserId = reviewer;
        request.ReviewedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return (true, "Demande refusée.");
    }
}