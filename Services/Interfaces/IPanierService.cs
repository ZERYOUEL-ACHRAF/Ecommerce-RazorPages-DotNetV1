using WebApplication1.Models;

namespace WebApplication1.Services.Interfaces
{
    /// <summary>
    /// Service applicatif de gestion du Panier.
    /// Larman (Controller / Pure Fabrication) + SOLID (SRP, DIP).
    /// </summary>
    public interface IPanierService
    {
        Panier ObtenirPanier();
        int ObtenirNombreArticles();
        Task<ResultatOperation> AjouterAuPanierAsync(int produitId, int quantite = 1);
        Task<ResultatOperation> ModifierQuantiteAsync(int produitId, int nouvelleQuantite);
        ResultatOperation RetirerDuPanier(int produitId);
        void ViderPanier();
    }
}
