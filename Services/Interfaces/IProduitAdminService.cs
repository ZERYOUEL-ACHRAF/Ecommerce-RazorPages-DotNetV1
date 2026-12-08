using WebApplication1.Models;

namespace WebApplication1.Services.Interfaces
{
    /// <summary>
    /// Contrat de gestion CRUD des produits pour la partie Admin.
    /// SOLID (ISP, SRP, DIP) + Larman (Controller / Pure Fabrication).
    /// </summary>
    public interface IProduitAdminService
    {
        Task<IList<Produit>> ObtenirTousAsync(ProduitCritereRecherche critere);
        Task<Produit?> ObtenirParIdAsync(int id);
        Task<ResultatOperation<Produit>> CreerAsync(Produit produit);
        Task<ResultatOperation> ModifierAsync(Produit produit);
        Task<ResultatOperation> SupprimerAsync(int id);
    }
}
