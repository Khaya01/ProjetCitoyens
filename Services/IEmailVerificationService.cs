using ProjetCitoyens.ViewModels;
namespace ProjetCitoyens.Services;



public interface IEmailVerificationService
{
    Task<Guid> CreatePendingRequestAsync(
        ContactFormVM form,
        CancellationToken cancellationToken = default);

    Task SendVerificationAsync(
        Guid pendingRequestId,
        CancellationToken cancellationToken = default);

    Task<bool> ConfirmAsync(
        string token,
        CancellationToken cancellationToken = default);
}