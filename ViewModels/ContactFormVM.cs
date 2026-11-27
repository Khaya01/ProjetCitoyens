using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;
using ProjetCitoyens.Services;
using ProjetCitoyens.Services.Activities;
using ProjetCitoyens.Services.Activities.ActivityCreation;
namespace ProjetCitoyens.ViewModels;

public class ContactFormVM
{
    private readonly IActivityRequestService _activityRequestService;

    private readonly ValidationMessageStore _messageStore;

    public ContactFormVM(IActivityRequestService activityRequestService)
    {
        Console.WriteLine("VM CREATED");
        _activityRequestService = activityRequestService;

        EditContext = new EditContext(this);
        _messageStore = new ValidationMessageStore(EditContext);
        EditContext.OnFieldChanged += (_, args) =>
        {
            _messageStore.Clear(args.FieldIdentifier);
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

    public double? Latitude { get; set; }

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

    [Required(ErrorMessage = "Une image est obligatoire.")]
    public string ActivityImage { get; set; } = string.Empty;

    public bool IsSubmitting { get; private set; }

    public bool VerificationEmailSent { get; private set; }

    public string? StatusMessage { get; private set; }

public async Task<bool> SubmitAsync()
{
    if (IsSubmitting)
    {
        return false;
    }

    ClearCustomErrors();
    StatusMessage = null;

    if (!EditContext.Validate())
    {
        return false;
    }

    IsSubmitting = true;
    EditContext.NotifyValidationStateChanged();

    try
    {
        var command = new SubmitActivityRequestCommand(
            UserName,
            UserFirstName,
            Email,
            ActivityName,
            ActivityDate!.Value,
            ActivityPlaces!.Value,
            ActivityDescription,
            ActivityImage,
            ActivityLocation,
            Latitude.HasValue ? (decimal)Latitude.Value : null,
            Longitude.HasValue ? (decimal)Longitude.Value : null);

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