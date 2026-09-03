using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Services;
using ProjetCitoyens.Models;
using ProjetCitoyens.Data;

namespace ProjetCitoyens.Services;

public class ActivityService : IActivityService
{
    private readonly AppDbContext _context;

    public ActivityService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(
        string activityName,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = activityName.Trim();

        return await _context.Activites.AnyAsync(
            activite => activite.Titre == normalizedName,
            cancellationToken);
    }

    public async Task<List<Activite>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Activites
            .AsNoTracking()
            .OrderBy(activite => activite.DateHeure)
            .ToListAsync(cancellationToken);
    }

    public async Task<Activite?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Activites
            .AsNoTracking()
            .FirstOrDefaultAsync(
                activite => activite.Id == id,
                cancellationToken);
    }

    public async Task<Activite> CreateAsync(
        Activite activite,
        CancellationToken cancellationToken = default)
    {
        _context.Activites.Add(activite);

        await _context.SaveChangesAsync(cancellationToken);

        return activite;
    }
}