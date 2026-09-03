using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;
using ProjetCitoyens.Services;

namespace ProjetCitoyens.ViewModels;

public class ContactFormVM
{
    private readonly IActivityService _activityService;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IActivityRequestService _activityRequestService;

    private readonly ValidationMessageStore _messageStore;

    public ContactFormVM(
        IActivityService activityService,
        IEmailVerificationService emailVerificationService,
        IActivityRequestService activityRequestService)
    {
        _activityService = activityService;
        _emailVerificationService = emailVerificationService;
        _activityRequestService = activityRequestService;

        EditContext = new EditContext(this);
        _messageStore = new ValidationMessageStore(EditContext);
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
        ErrorMessage = "La description doit contenir entre 10 et 2000 caractères.")]
    public string ActivityDescription { get; set; } = string.Empty;

    [Required(ErrorMessage = "Une image est obligatoire.")]
    public string ActivityImage { get; set; } = string.Empty;

    public bool IsSubmitting { get; private set; }

    public bool VerificationEmailSent { get; private set; }

    public async Task<bool> SubmitAsync()
    {
        if (IsSubmitting)
        {
            return false;
        }

        ClearCustomErrors();

        // Run DataAnnotations validation.
        if (!EditContext.Validate())
        {
            return false;
        }

        IsSubmitting = true;
        EditContext.NotifyValidationStateChanged();

        try
        {
            ActivityName = ActivityName.Trim();
            Email = Email.Trim().ToLowerInvariant();

            var hasBusinessErrors = false;

            // Async uniqueness check.
            var nameAlreadyExists =
                await _activityService.ExistsAsync(ActivityName);

            if (nameAlreadyExists)
            {
                AddError(
                    nameof(ActivityName),
                    "Une activité porte déjà ce nom.");

                hasBusinessErrors = true;
            }

            // Syntax validation is done by [EmailAddress].
            // This check confirms that the user owns the email address.
            var pendingRequestId =
                await _emailVerificationService.CreatePendingRequestAsync(this);

                await _emailVerificationService.SendVerificationAsync(pendingRequestId);

                VerificationEmailSent = true;

                AddError(
                    nameof(Email),
                    "Un courriel de vérification vous a été envoyé. " +
                    "Vous devez vérifier votre adresse avant que la demande soit transmise.");

                hasBusinessErrors = true;
            if (hasBusinessErrors)
            {
                EditContext.NotifyValidationStateChanged();
                return false;
            }

            await _activityRequestService.CreateAsync(new ActivityRequestDto
            {
                UserName = UserName.Trim(),
                UserFirstName = UserFirstName.Trim(),
                Email = Email,
                ActivityName = ActivityName,
                ActivityDate = ActivityDate!.Value,
                ActivityPlaces = ActivityPlaces!.Value,
                ActivityDescription = ActivityDescription.Trim(),
                ActivityImage = ActivityImage.Trim()
            });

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