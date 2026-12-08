using WebApplication1.Models;

namespace WebApplication1.Repositories.Interfaces
{
    /// <summary>
    /// Contrat d'accès aux données Client.
    /// Larman (Pure Fabrication, Indirection) + SOLID (DIP, ISP).
    /// </summary>
    public interface IClientRepository
    {
        Task<Client?> ObtenirParIdAsync(int id);
        Task<Client?> ObtenirParEmailAsync(string email);
        Task<bool> EmailExisteAsync(string email);
        Task AjouterAsync(Client client);
        Task MettreAJourAsync(Client client);
    }
}
