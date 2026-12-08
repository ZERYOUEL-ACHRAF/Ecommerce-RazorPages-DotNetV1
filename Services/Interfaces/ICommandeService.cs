using WebApplication1.Models;

namespace WebApplication1.Services.Interfaces
{
    /// <summary>
    /// Service applicatif de gestion des Commandes (passage, consultation, suivi).
    /// Larman (Controller / Pure Fabrication) + SOLID (SRP, DIP).
    /// </summary>
    public interface ICommandeService
    {
        Task<bool> EstPremiereCommandeClientAsync(int? clientId);
        Task<ResultatOperation<Commande>> PasserCommandeAsync(int clientId, string adresseLivraison);
        Task<IList<Commande>> ObtenirCommandesClientAsync(int clientId);
        Task<Commande?> ObtenirDetailsCommandeAsync(int commandeId, int? clientIdFiltre = null);
        Task<IList<Commande>> ObtenirToutesCommandesAsync();
        Task<ResultatOperation> ChangerStatutAsync(int commandeId, StatutCommande nouveauStatut);
    }
}
