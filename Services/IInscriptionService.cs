// Services/IInscriptionService.cs
using ProjetCitoyens.Models;

namespace ProjetCitoyens.Services;

public interface IInscriptionService
{
    Task<(bool Succes, string Message)> InscrireAsync(int activiteId, string prenom, string nom, string courriel);
}