using Microsoft.AspNetCore.Components.Forms;
using ProjetCitoyens.Models;

namespace ProjetCitoyens.Services.Activities.ActivityCreation;

public class ActivityFileStorageService : IActivityFileStorageService
{
    private readonly IWebHostEnvironment _environment;

    private const long MaxImageSize = 5 * 1024 * 1024;
    private const long MaxDocumentSize = 10 * 1024 * 1024;

    private static readonly HashSet<string> ImageExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

    private static readonly HashSet<string> DocumentExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".jpg", ".jpeg", ".png", ".docx"
        };

    public ActivityFileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<List<ActivityRequestDocument>> SaveRequestFilesAsync(
        int requestId,
        IBrowserFile mainImage,
        IReadOnlyList<IBrowserFile> additionalDocuments,
        CancellationToken cancellationToken = default)
    {
        if (mainImage is null)
            throw new InvalidOperationException("Une image principale est obligatoire.");

        var folder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "activity-requests",
            requestId.ToString());

        Directory.CreateDirectory(folder);

        var documents = new List<ActivityRequestDocument>();

        try
        {
            // Save the main image.
            documents.Add(await SaveFileAsync(
                mainImage,
                folder,
                requestId,
                isMainImage: true,
                ImageExtensions,
                MaxImageSize,
                cancellationToken));

            // Save additional documents.
            if (additionalDocuments.Count > 5)
                throw new InvalidOperationException(
                    "Vous pouvez ajouter un maximum de 5 documents.");

            foreach (var file in additionalDocuments)
            {
                documents.Add(await SaveFileAsync(
                    file,
                    folder,
                    requestId,
                    isMainImage: false,
                    DocumentExtensions,
                    MaxDocumentSize,
                    cancellationToken));
            }

            return documents;
        }
        catch
        {
            // Remove partially saved files if anything fails.
            if (Directory.Exists(folder))
                Directory.Delete(folder, recursive: true);

            throw;
        }
    }

    private static async Task<ActivityRequestDocument> SaveFileAsync(
        IBrowserFile file,
        string folder,
        int requestId,
        bool isMainImage,
        HashSet<string> allowedExtensions,
        long maxSize,
        CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(file.Name);

        if (!allowedExtensions.Contains(extension))
            throw new InvalidOperationException(
                $"Le type de fichier {extension} n'est pas autorisé.");

        if (file.Size > maxSize)
            throw new InvalidOperationException(
                $"Le fichier {file.Name} dépasse la taille maximale autorisée.");

        var generatedName = $"{Guid.NewGuid()}{extension}";
        var physicalPath = Path.Combine(folder, generatedName);

        await using (var input = file.OpenReadStream(maxSize, cancellationToken))
        await using (var output = new FileStream(
            physicalPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None))
        {
            await input.CopyToAsync(output, cancellationToken);
        }

        var relativePath =
            $"uploads/activity-requests/{requestId}/{generatedName}";

        return new ActivityRequestDocument
        {
            IdActivityRequest = requestId,
            NomFichier = Path.GetFileName(file.Name),
            CheminFichier = relativePath,
            TypeMime = file.ContentType,
            Taille = checked((ulong)file.Size),
            DateAjout = DateTime.UtcNow,
            EstImagePrincipale = isMainImage
        };
    }
    public Task DeleteRequestFilesAsync(
    int requestId,
    CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var folder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "activity-requests",
            requestId.ToString());

        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);

        return Task.CompletedTask;
    }

    public async Task<List<DocumentActivite>> SaveActivityFilesAsync(
    int activityId,
    IBrowserFile mainImage,
    IReadOnlyList<IBrowserFile> additionalDocuments,
    CancellationToken cancellationToken = default)
{
    if (mainImage is null)
        throw new InvalidOperationException(
            "Une image principale est obligatoire.");

    if (additionalDocuments.Count > 5)
        throw new InvalidOperationException(
            "Vous pouvez ajouter un maximum de 5 documents.");

    var folder = Path.Combine(
        _environment.WebRootPath,
        "uploads",
        "activities",
        activityId.ToString());

    Directory.CreateDirectory(folder);

    var documents = new List<DocumentActivite>();

    try
    {
        documents.Add(await SaveActivityFileAsync(
            mainImage,
            folder,
            activityId,
            isMainImage: true,
            ImageExtensions,
            MaxImageSize,
            cancellationToken));

        foreach (var file in additionalDocuments)
        {
            documents.Add(await SaveActivityFileAsync(
                file,
                folder,
                activityId,
                isMainImage: false,
                DocumentExtensions,
                MaxDocumentSize,
                cancellationToken));
        }

        return documents;
    }
    catch
    {
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);

        throw;
    }
}

private static async Task<DocumentActivite> SaveActivityFileAsync(
    IBrowserFile file,
    string folder,
    int activityId,
    bool isMainImage,
    HashSet<string> allowedExtensions,
    long maxSize,
    CancellationToken cancellationToken)
{
    var extension = Path.GetExtension(file.Name);

    if (!allowedExtensions.Contains(extension))
        throw new InvalidOperationException(
            $"Le type de fichier {extension} n'est pas autorisé.");

    if (file.Size > maxSize)
        throw new InvalidOperationException(
            $"Le fichier {file.Name} dépasse la taille maximale autorisée.");

    var generatedName = $"{Guid.NewGuid()}{extension}";
    var physicalPath = Path.Combine(folder, generatedName);

    await using (var input = file.OpenReadStream(maxSize, cancellationToken))
    await using (var output = new FileStream(
        physicalPath,
        FileMode.CreateNew,
        FileAccess.Write,
        FileShare.None))
    {
        await input.CopyToAsync(output, cancellationToken);
    }

    var relativePath =
        $"uploads/activities/{activityId}/{generatedName}";

    return new DocumentActivite
    {
        IdActivite = activityId,
        NomFichier = Path.GetFileName(file.Name),
        CheminFichier = relativePath,
        TypeMime = file.ContentType,
        Taille = checked((ulong)file.Size),
        DateAjout = DateTime.UtcNow,
        EstImagePrincipale = isMainImage
    };
}

public Task DeleteActivityFilesAsync(
    int activityId,
    CancellationToken cancellationToken = default)
{
    cancellationToken.ThrowIfCancellationRequested();

    var folder = Path.Combine(
        _environment.WebRootPath,
        "uploads",
        "activities",
        activityId.ToString());

    if (Directory.Exists(folder))
        Directory.Delete(folder, recursive: true);

    return Task.CompletedTask;
}
}