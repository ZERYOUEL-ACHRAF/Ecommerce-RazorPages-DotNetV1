using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services
{
    /// <summary>
    /// Règle métier : livraison gratuite sur la première commande ou dès 500 DH d'achat (inspiré de l'offre vitrine).
    /// SOLID (OCP) + Larman (Polymorphism).
    /// </summary>
    public class CalculateurLivraisonPremiereCommande : ICalculateurFraisLivraison
    {
        public const decimal SeuilLivraisonGratuite = 500.00m;
        public const decimal TarifStandard = 30.00m;

        public decimal CalculerFrais(Panier panier, bool estPremiereCommande)
        {
            if (panier.EstVide)
            {
                return 0m;
            }

            if (estPremiereCommande || panier.CalculerTotal() >= SeuilLivraisonGratuite)
            {
                return 0m;
            }

            return TarifStandard;
        }

        public string ObtenirLibelleRegle(Panier panier, bool estPremiereCommande)
        {
            if (panier.EstVide)
            {
                return "0,00 DH";
            }

            if (estPremiereCommande)
            {
                return "Gratuite (1ère commande)";
            }

            if (panier.CalculerTotal() >= SeuilLivraisonGratuite)
            {
                return $"Gratuite (dès {SeuilLivraisonGratuite:0} DH)";
            }

            return $"{TarifStandard:0.00} DH";
        }
    }
}
