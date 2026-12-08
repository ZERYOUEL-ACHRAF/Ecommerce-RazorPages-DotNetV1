using WebApplication1.Models;

namespace WebApplication1.Repositories.Interfaces
{
    /// <summary>
    /// Contrat d'accès aux données Commande.
    /// Larman (Pure Fabrication, Indirection) + SOLID (DIP, ISP).
    /// </summary>
    public interface ICommandeRepository
    {
        Task<Commande?> ObtenirParIdAvecDetailsAsync(int id);
        Task<IList<Commande>> ObtenirParClientAsync(int clientId);
        Task<IList<Commande>> ObtenirToutesAsync();
        Task<bool> ClientADejaCommandeAsync(int clientId);
        Task AjouterAsync(Commande commande);
        Task MettreAJourAsync(Commande commande);
    }
}
