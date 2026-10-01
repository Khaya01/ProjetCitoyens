using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Data;
public class SQLService{

    private readonly AppDbContext _db;

    public Task<bool> ActivityNameExistsAsync( string activityName, CancellationToken cancellationToken = default)
    {
        return _db.Activites.AnyAsync(x => x.Titre == activityName, cancellationToken);
    }

    public Task<bool> PendingRequestNameExistsAsync(string activityName, CancellationToken cancellationToken = default)
    {
        return _db.ActivityRequests.AnyAsync(
            x => x.ActivityName == activityName &&
                 x.Status != ActivityRequestStatus.Rejected.ToString() &&
                 x.Status != ActivityRequestStatus.Expired.ToString(),
            cancellationToken);
    }


}