using Microsoft.AspNetCore.Components.Forms;
using ProjetCitoyens.Models;

namespace ProjetCitoyens.Services.Activities.ActivityCreation;

public interface IActivityFileStorageService
{
    Task<List<ActivityRequestDocument>> SaveRequestFilesAsync(
        int requestId,
        IBrowserFile mainImage,
        IReadOnlyList<IBrowserFile> additionalDocuments,
        CancellationToken cancellationToken = default);

    Task DeleteRequestFilesAsync(
    int requestId,
    CancellationToken cancellationToken = default);

    Task<List<DocumentActivite>> SaveActivityFilesAsync(
    int activityId,
    IBrowserFile mainImage,
    IReadOnlyList<IBrowserFile> additionalDocuments,
    CancellationToken cancellationToken = default);

Task DeleteActivityFilesAsync(
    int activityId,
    CancellationToken cancellationToken = default);
}