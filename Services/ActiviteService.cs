using ProjetCitoyens.Models;
using ProjetCitoyens.Data;
using Microsoft.EntityFrameworkCore;


public class ActiviteService : IActiviteService
{
    private readonly AppDbContext _db;

    public ActiviteService(AppDbContext db) => _db = db;

    public async Task<List<Activite>> GetActivitesOuvertesAsync()
    {
        return await _db.Activites
            .Where(a => a.Statut == StatutActivite.Ouverte)
            .Include(a => a.Inscriptions)
            .ToListAsync();
    }

    public async Task<Activite?> GetByIdAsync(int id)
    {
        return await _db.Activites
            .Include(a => a.Inscriptions)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Activite> CreerAsync(Activite activite)
{
    activite.Statut = StatutActivite.Ouverte;

    _db.Activites.Add(activite);
    await _db.SaveChangesAsync();

    return activite;
}

    public int CalculerPlacesRestantes(Activite activite)
    {
        if (activite == null) throw new ArgumentNullException(nameof(activite));

        var confirmees = activite.Inscriptions.Count(i => i.Statut == StatutInscription.Confirmee);
        return activite.CapaciteMax - confirmees;
    }
}