using WebApplication1.Models;

namespace WebApplication1.Services.Interfaces
{
    /// <summary>
    /// Stratégie de calcul des frais de livraison.
    /// SOLID (OCP : extensible par nouvelles stratégies sans modifier CommandeService)
    /// et Larman (Polymorphism / Protected Variations).
    /// </summary>
    public interface ICalculateurFraisLivraison
    {
        decimal CalculerFrais(Panier panier, bool estPremiereCommande);
        string ObtenirLibelleRegle(Panier panier, bool estPremiereCommande);
    }
}
