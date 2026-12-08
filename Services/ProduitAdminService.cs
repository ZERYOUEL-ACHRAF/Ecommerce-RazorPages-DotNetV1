using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services
{
    /// <summary>
    /// Service d'administration des produits.
    /// SOLID (SRP, ISP, DIP) + Larman (Controller).
    /// </summary>
    public class ProduitAdminService : IProduitAdminService
    {
        private readonly IProduitRepository _produitRepository;

        public ProduitAdminService(IProduitRepository produitRepository)
        {
            _produitRepository = produitRepository;
        }

        public Task<IList<Produit>> ObtenirTousAsync(ProduitCritereRecherche critere)
        {
            return _produitRepository.RechercherAsync(critere);
        }

        public Task<Produit?> ObtenirParIdAsync(int id)
        {
            return _produitRepository.ObtenirParIdAsync(id);
        }

        public async Task<ResultatOperation<Produit>> CreerAsync(Produit produit)
        {
            if (string.IsNullOrWhiteSpace(produit.Categorie))
            {
                produit.Categorie = "Général";
            }

            await _produitRepository.AjouterAsync(produit);
            return ResultatOperation<Produit>.Ok(produit, $"Le produit '{produit.Nom}' a été ajouté.");
        }

        public async Task<ResultatOperation> ModifierAsync(Produit produit)
        {
            var existant = await _produitRepository.ObtenirParIdAsync(produit.Id);
            if (existant == null)
            {
                return ResultatOperation.Echec("Produit introuvable.");
            }

            if (string.IsNullOrWhiteSpace(produit.Categorie))
            {
                produit.Categorie = "Général";
            }

            await _produitRepository.MettreAJourAsync(produit);
            return ResultatOperation.Ok($"Le produit '{produit.Nom}' a été mis à jour.");
        }

        public async Task<ResultatOperation> SupprimerAsync(int id)
        {
            var produit = await _produitRepository.ObtenirParIdAsync(id);
            if (produit == null)
            {
                return ResultatOperation.Echec("Produit introuvable.");
            }

            if (await _produitRepository.EstUtiliseDansCommandeAsync(id))
            {
                return ResultatOperation.Echec($"Impossible de supprimer '{produit.Nom}' car il figure dans des commandes existantes. Mettez son stock à 0 pour le retirer de la vente.");
            }

            await _produitRepository.SupprimerAsync(produit);
            return ResultatOperation.Ok($"Le produit '{produit.Nom}' a été supprimé.");
        }
    }
}
