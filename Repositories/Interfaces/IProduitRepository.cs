using WebApplication1.Models;

namespace WebApplication1.Repositories.Interfaces
{
    /// <summary>
    /// Contrat d'accès aux données Produit.
    /// Larman (Indirection / Protected Variations) + SOLID (DIP, ISP).
    /// </summary>
    public interface IProduitRepository
    {
        Task<IList<Produit>> RechercherAsync(ProduitCritereRecherche critere);
        Task<IList<Produit>> ObtenirEnVedetteAsync(int nombre);
        Task<IList<string>> ObtenirCategoriesAsync();
        Task<Produit?> ObtenirParIdAsync(int id);
        Task AjouterAsync(Produit produit);
        Task MettreAJourAsync(Produit produit);
        Task SupprimerAsync(Produit produit);
        Task<bool> EstUtiliseDansCommandeAsync(int produitId);
    }
}
