using WebApplication1.Models;

namespace WebApplication1.Services.Interfaces
{
    /// <summary>
    /// Contrat lecture/recherche du catalogue pour la partie Client.
    /// SOLID (ISP) : le client n'est pas couplé aux opérations d'administration (création/suppression).
    /// </summary>
    public interface IProduitCatalogueService
    {
        Task<IList<Produit>> RechercherAsync(ProduitCritereRecherche critere);
        Task<IList<Produit>> ObtenirEnVedetteAsync(int nombre = 8);
        Task<IList<string>> ObtenirCategoriesAsync();
        Task<Produit?> ObtenirParIdAsync(int id);
    }
}
