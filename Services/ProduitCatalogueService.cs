using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services
{
    /// <summary>
    /// Service lecture/recherche catalogue côté Client.
    /// SOLID (ISP, DIP) + Larman (Controller).
    /// </summary>
    public class ProduitCatalogueService : IProduitCatalogueService
    {
        private readonly IProduitRepository _produitRepository;

        public ProduitCatalogueService(IProduitRepository produitRepository)
        {
            _produitRepository = produitRepository;
        }

        public Task<IList<Produit>> RechercherAsync(ProduitCritereRecherche critere)
        {
            return _produitRepository.RechercherAsync(critere);
        }

        public Task<IList<Produit>> ObtenirEnVedetteAsync(int nombre = 8)
        {
            return _produitRepository.ObtenirEnVedetteAsync(nombre);
        }

        public Task<IList<string>> ObtenirCategoriesAsync()
        {
            return _produitRepository.ObtenirCategoriesAsync();
        }

        public Task<Produit?> ObtenirParIdAsync(int id)
        {
            return _produitRepository.ObtenirParIdAsync(id);
        }
    }
}
