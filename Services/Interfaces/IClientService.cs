using WebApplication1.Models;

namespace WebApplication1.Services.Interfaces
{
    /// <summary>
    /// Service applicatif de gestion du Client (inscription, connexion, profil).
    /// Larman (Controller / Pure Fabrication) + SOLID (SRP, DIP).
    /// </summary>
    public interface IClientService
    {
        Task<ResultatOperation<Client>> InscrireAsync(string nomComplet, string email, string motDePasse, string adresseLivraison, string? telephone);
        Task<ResultatOperation<Client>> AuthentifierAsync(string email, string motDePasse);
        void Deconnecter();
        int? ObtenirClientConnecteId();
        string? ObtenirPrenomClientConnecte();
        Task<Client?> ObtenirClientConnecteAsync();
        Task<ResultatOperation<Client>> MettreAJourProfilAsync(int clientId, string nomComplet, string adresseLivraison, string? telephone);
    }
}
