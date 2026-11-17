// Services/IInscriptionService.cs
using ProjetCitoyens.Models;
using ProjetCitoyens.DTOs.Inscription;
namespace ProjetCitoyens.Services;

public interface IInscriptionService
{
    //Task<(bool Succes, string Message)> InscrireAsync(int activiteId, string prenom, string nom, string courriel);
    Task<(bool Succes, string Message)> InscrireAsync(
        CreateInscriptionRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> VerifyInscription(string token);
}