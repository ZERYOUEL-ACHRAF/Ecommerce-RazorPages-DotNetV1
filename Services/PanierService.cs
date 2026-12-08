using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services
{
    /// <summary>
    /// Contrôleur applicatif du Panier.
    /// Larman (Controller / Pure Fabrication) : coordonne IProduitRepository, le domaine Panier et IPanierStorage.
    /// </summary>
    public class PanierService : IPanierService
    {
        private readonly IPanierStorage _panierStorage;
        private readonly IProduitRepository _produitRepository;

        public PanierService(IPanierStorage panierStorage, IProduitRepository produitRepository)
        {
            _panierStorage = panierStorage;
            _produitRepository = produitRepository;
        }

        public Panier ObtenirPanier()
        {
            return _panierStorage.Charger();
        }

        public int ObtenirNombreArticles()
        {
            return _panierStorage.Charger().CalculerNombreArticles();
        }

        public async Task<ResultatOperation> AjouterAuPanierAsync(int produitId, int quantite = 1)
        {
            if (quantite <= 0)
            {
                return ResultatOperation.Echec("La quantité doit être d'au moins 1.");
            }

            var produit = await _produitRepository.ObtenirParIdAsync(produitId);
            if (produit == null)
            {
                return ResultatOperation.Echec("Ce produit n'existe plus.");
            }

            var panier = _panierStorage.Charger();
            try
            {
                panier.AjouterArticle(produit, quantite);
                _panierStorage.Sauvegarder(panier);
                return ResultatOperation.Ok($"'{produit.Nom}' a été ajouté au panier.");
            }
            catch (InvalidOperationException ex)
            {
                return ResultatOperation.Echec(ex.Message);
            }
        }

        public async Task<ResultatOperation> ModifierQuantiteAsync(int produitId, int nouvelleQuantite)
        {
            var panier = _panierStorage.Charger();

            if (nouvelleQuantite <= 0)
            {
                panier.SupprimerArticle(produitId);
                _panierStorage.Sauvegarder(panier);
                return ResultatOperation.Ok("Article retiré du panier.");
            }

            var produit = await _produitRepository.ObtenirParIdAsync(produitId);
            if (produit == null)
            {
                panier.SupprimerArticle(produitId);
                _panierStorage.Sauvegarder(panier);
                return ResultatOperation.Echec("Ce produit n'est plus disponible.");
            }

            try
            {
                panier.ModifierQuantite(produitId, nouvelleQuantite, produit.Stock);
                _panierStorage.Sauvegarder(panier);
                return ResultatOperation.Ok("Quantité mise à jour.");
            }
            catch (InvalidOperationException ex)
            {
                return ResultatOperation.Echec(ex.Message);
            }
        }

        public ResultatOperation RetirerDuPanier(int produitId)
        {
            var panier = _panierStorage.Charger();
            panier.SupprimerArticle(produitId);
            _panierStorage.Sauvegarder(panier);
            return ResultatOperation.Ok("Article retiré du panier.");
        }

        public void ViderPanier()
        {
            _panierStorage.Supprimer();
        }
    }
}
