using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;
using ProjetCitoyens.Services.Activities.ActivityCreation;
using ProjetCitoyens.Services.Activities.DTOs.Activity;
using ProjetCitoyens.Models;

namespace ProjetCitoyens.ViewModels;

public class ActivityCreationFormVM
{
    private readonly IActivityRequestService _activityRequestService;
    private readonly IActiviteService _activiteService;
    private readonly ValidationMessageStore _messageStore;
    private const long MaxMainImageSize = 5 * 1024 * 1024;
    private const long MaxAdditionalDocumentSize = 10 * 1024 * 1024;
    private const int MaxAdditionalDocuments = 5;
    private static readonly string[] MainImageExtensions =
        [".jpg", ".jpeg", ".png", ".webp"];

    private static readonly string[] AdditionalDocumentExtensions =
        [".pdf", ".jpg", ".jpeg", ".png", ".docx"];
    
    public ActivityCreationFormVM(IActivityRequestService activityRequestService, IActiviteService activiteService)
    {
        _activityRequestService = activityRequestService;
        _activiteService = activiteService;
        EditContext = new EditContext(this);
        _messageStore = new ValidationMessageStore(EditContext);

        EditContext.OnFieldChanged += (_, args) =>
        {
            _messageStore.Clear(args.FieldIdentifier);
            EditContext.NotifyValidationStateChanged();
        };
    }

    public EditContext EditContext { get; }

    // User data

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères.")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(50, ErrorMessage = "Le prénom ne peut pas dépasser 50 caractères.")]
    public string UserFirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse courriel est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'adresse courriel n'est pas valide.")]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le lieu de l'activité est obligatoire.")]
    [StringLength(250, ErrorMessage = "Le lieu ne peut pas dépasser 250 caractères.")]
    public string ActivityLocation { get; set; } = string.Empty;

    [Required(ErrorMessage = "La latitude est obligatoire.")]
    public double? Latitude { get; set; }

    [Required(ErrorMessage = "La longitude est obligatoire.")]
    public double? Longitude { get; set; }

    // Activity data

    [Required(ErrorMessage = "Le nom de l'activité est obligatoire.")]
    [StringLength(50, MinimumLength = 3,
        ErrorMessage = "Le nom de l'activité doit contenir entre 3 et 50 caractères.")]
    public string ActivityName { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date de l'activité est obligatoire.")]
    public DateTime? ActivityDate { get; set; }

    [Required(ErrorMessage = "Le nombre de places est obligatoire.")]
    [Range(1, 10000, ErrorMessage = "Le nombre de places doit être supérieur à zéro.")]
    public int? ActivityPlaces { get; set; }

    [Required(ErrorMessage = "La description est obligatoire.")]
    [StringLength(
        2000,
        MinimumLength = 1,
        ErrorMessage = "La description doit contenir entre 1 et 2000 caractères.")]
    public string ActivityDescription { get; set; } = string.Empty;

    [Required(ErrorMessage = "Une image principale est obligatoire.")]
    public IBrowserFile? ActivityImageFile { get; private set; }
    public List<IBrowserFile> AdditionalDocuments { get; private set; } = [];    
    
    public bool IsSubmitting { get; private set; }
    public bool VerificationEmailSent { get; private set; }
    public string? StatusMessage { get; private set; }

    public void SetActivityImage(IBrowserFile? file)
    {
        ActivityImageFile = file;

        _messageStore.Clear(EditContext.Field(nameof(ActivityImageFile)));
        
        EditContext.NotifyValidationStateChanged();
    }
    public void SetAdditionalDocuments(InputFileChangeEventArgs args)
    {
        var field = EditContext.Field(nameof(AdditionalDocuments));
        _messageStore.Clear(field);

        if (args.FileCount > MaxAdditionalDocuments)
        {
            AdditionalDocuments.Clear();

            _messageStore.Add(
                field,
                $"Vous pouvez sélectionner un maximum de {MaxAdditionalDocuments} documents.");

            EditContext.NotifyValidationStateChanged();
            return;
        }

        AdditionalDocuments = args.GetMultipleFiles(MaxAdditionalDocuments).ToList();

        EditContext.NotifyValidationStateChanged();
    }

    private bool ValidateUploads()
    {
        var valid = true;

        var imageField = EditContext.Field(nameof(ActivityImageFile));
        var documentsField = EditContext.Field(nameof(AdditionalDocuments));

        _messageStore.Clear(imageField);
        _messageStore.Clear(documentsField);

        
        // Main image

        if (ActivityImageFile is null)
        {
            _messageStore.Add(
                imageField,
                "Une image principale est obligatoire.");

            valid = false;
        }
        else
        {
            var extension = Path.GetExtension(ActivityImageFile.Name).ToLowerInvariant();

            if (!MainImageExtensions.Contains(extension))
            {
                _messageStore.Add(
                    imageField,
                    "L'image doit être au format JPG, JPEG, PNG ou WEBP.");

                valid = false;
            }

            if (ActivityImageFile.Size > MaxMainImageSize)
            {
                _messageStore.Add(
                    imageField,
                    "L'image ne doit pas dépasser 5 Mo.");

                valid = false;
            }
        }

        // Additional documents

        if (AdditionalDocuments.Count > MaxAdditionalDocuments)
        {
            _messageStore.Add(
                documentsField,
                $"Vous pouvez sélectionner un maximum de {MaxAdditionalDocuments} documents.");

            valid = false;
        }

        foreach (var file in AdditionalDocuments)
        {
            var extension = Path.GetExtension(file.Name).ToLowerInvariant();

            if (!AdditionalDocumentExtensions.Contains(extension))
            {
                _messageStore.Add(
                    documentsField,
                    $"Le format du fichier « {file.Name} » n'est pas autorisé.");

                valid = false;
            }

            if (file.Size > MaxAdditionalDocumentSize)
            {
                _messageStore.Add(
                    documentsField,
                    $"Le fichier « {file.Name} » dépasse la limite de 10 Mo.");

                valid = false;
            }
        }

        // Lieu : il faut avoir choisi un résultat dans la liste
        var lieuField = EditContext.Field(nameof(ActivityLocation));
        _messageStore.Clear(lieuField);

        if (Latitude is null || Longitude is null)
        {
            _messageStore.Add(
                lieuField,
                "Veuillez rechercher l'adresse et sélectionner un résultat dans la liste.");
            valid = false;
        }

        EditContext.NotifyValidationStateChanged();
        return valid;

    }

    public async Task<bool> SubmitAsync()
    {
        if (IsSubmitting)
        {
            return false;
        }

        ClearCustomErrors();
        StatusMessage = null;

        var formIsValid = EditContext.Validate();
        var uploadsAreValid = ValidateUploads();

        if (!formIsValid || !uploadsAreValid)
                return false;

        IsSubmitting = true;
        EditContext.NotifyValidationStateChanged();

        try
        {
            var command = new SubmitActivityRequestCommandDTO(
                    UserName,
                    UserFirstName,
                    Email,
                    ActivityName,
                    ActivityDate!.Value,
                    ActivityPlaces!.Value,
                    ActivityDescription,
                    ActivityImageFile!,
                    AdditionalDocuments.ToList(),
                    ActivityLocation,
                    (decimal?)Latitude,
                    (decimal?)Longitude);

            var result = await _activityRequestService.SubmitAsync(command);

            if (!result.Success)
            {
                foreach (var fieldErrors in result.Errors)
                {
                    foreach (var message in fieldErrors.Value)
                    {
                        AddError(fieldErrors.Key, message);
                    }
                }

                EditContext.NotifyValidationStateChanged();
                return false;
            }

            VerificationEmailSent = true;

            StatusMessage =
                "Votre demande a été enregistrée. " +
                "Un courriel de vérification vous a été envoyé.";

            return true;
        }
        catch (Exception ex)
            {
                StatusMessage =
                    "Une erreur est survenue lors de l'envoi de votre demande. Veuillez réessayer.";

                return false;
            }
        finally
            {
                IsSubmitting = false;
                EditContext.NotifyValidationStateChanged();
            }
    }


private bool ValidateAdminForm()
{
    bool valid = true;

    // Validate only the fields used by the admin form.
    if (!ValidateProperty(nameof(ActivityName), ActivityName))
        valid = false;

    if (!ValidateProperty(nameof(ActivityDescription), ActivityDescription))
        valid = false;

    if (!ValidateProperty(nameof(ActivityDate), ActivityDate))
        valid = false;

    if (!ValidateProperty(nameof(ActivityPlaces), ActivityPlaces))
        valid = false;

    if (!ValidateProperty(nameof(ActivityLocation), ActivityLocation))
        valid = false;

    // The activity must start more than 24 hours from now.
    if (ActivityDate is not null &&
        ActivityDate.Value <= DateTime.Now.AddHours(24))
    {
        AddError(
            nameof(ActivityDate),
            "L'activité doit commencer dans plus de 24 heures.");

        valid = false;
    }

    // The address must have been selected from the suggestions.
    if (Latitude is null || Longitude is null)
    {
        AddError(
            nameof(ActivityLocation),
            "Veuillez rechercher l'adresse et sélectionner un résultat dans la liste.");

        valid = false;
    }

    EditContext.NotifyValidationStateChanged();

    return valid;
}

    private bool ValidateProperty<T>(string propertyName, T value)
    {
        var context = new ValidationContext(this)
        {
            MemberName = propertyName
        };

        var results = new List<ValidationResult>();

        bool valid = Validator.TryValidateProperty(value, context, results);

        foreach (var result in results)
        {
            AddError(
                propertyName,
                result.ErrorMessage ?? "Valeur invalide.");
        }

        return valid;
    }


    
    public async Task<bool> SubmitAdminAsync()
    {
        if (IsSubmitting)
            return false;

        ClearCustomErrors();
        StatusMessage = null;

        var formIsValid = ValidateAdminForm();
        var uploadsAreValid = ValidateUploads();

        if (!formIsValid || !uploadsAreValid)
            return false;

        IsSubmitting = true;
        EditContext.NotifyValidationStateChanged();

        try
        {
            Activite activite = new()
            {
                Titre = ActivityName.Trim(),
                Description = ActivityDescription.Trim(),
                DateHeure = ActivityDate!.Value,
                Location = ActivityLocation.Trim(),
                Latitude = (decimal)Latitude!.Value,
                Longitude = (decimal)Longitude!.Value,
                CapaciteMax = ActivityPlaces!.Value,
            };

            Activite activiteCree = await _activiteService.CreerAvecFichiersAsync(activite, ActivityImageFile!, AdditionalDocuments);

            StatusMessage =
                $"Activité créée avec succès. Identifiant : {activiteCree.Id}";

            return true;
        }
        catch (Exception ex)
        {
            // Log the exception here when a logger is injected.
            StatusMessage =
                "Une erreur est survenue lors de la création de l'activité.";

            return false;
        }
        finally
        {
            IsSubmitting = false;
            EditContext.NotifyValidationStateChanged();
        }
    }


        private void AddError(string propertyName, string message)
        {
            var field = EditContext.Field(propertyName);
            _messageStore.Add(field, message);
        }

        private void ClearCustomErrors()
        {
            _messageStore.Clear();
            VerificationEmailSent = false;
            EditContext.NotifyValidationStateChanged();
        }
    }