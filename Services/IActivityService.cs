namespace ProjetCitoyens.Services;
using ProjetCitoyens.Models;
public interface IActivityService
{
    Task<bool> ExistsAsync(
        string activityName,
        CancellationToken cancellationToken = default);

    Task<List<Activite>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Activite?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Activite> CreateAsync(
        Activite activite,
        CancellationToken cancellationToken = default);
    
    Task<List<Activite>> GetActiviteOuverteAsync(
        CancellationToken cancellationToken = default);
    

        
}