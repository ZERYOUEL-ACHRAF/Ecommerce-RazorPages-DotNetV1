using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages
{
    /// <summary>
    /// Page d'accueil Client (Vitrine E-Commerce).
    /// Larman (Controller) : délègue les cas d'utilisation aux services métier (IProduitCatalogueService, IPanierService).
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly IProduitCatalogueService _catalogueService;
        private readonly IPanierService _panierService;

        public IndexModel(IProduitCatalogueService catalogueService, IPanierService panierService)
        {
            _catalogueService = catalogueService;
            _panierService = panierService;
        }

        public IList<Produit> Produits { get; private set; } = new List<Produit>();
        public IList<string> Categories { get; private set; } = new List<string>();

        [BindProperty(SupportsGet = true)]
        public string? SearchNom { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Categorie { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? PrixMax { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool UniquementEnStock { get; set; }

        public bool EstFiltreActif =>
            !string.IsNullOrWhiteSpace(SearchNom) ||
            !string.IsNullOrWhiteSpace(Categorie) ||
            PrixMax.HasValue ||
            UniquementEnStock;

        public async Task OnGetAsync()
        {
            Categories = await _catalogueService.ObtenirCategoriesAsync();
            Produits = await _catalogueService.RechercherAsync(new ProduitCritereRecherche
            {
                SearchNom = SearchNom,
                Categorie = Categorie,
                PrixMax = PrixMax,
                UniquementEnStock = UniquementEnStock
            });
        }

        public async Task<IActionResult> OnPostAjouterAuPanierAsync(int produitId, int quantite = 1)
        {
            var resultat = await _panierService.AjouterAuPanierAsync(produitId, quantite);
            TempData[resultat.Succes ? "FlashSucces" : "FlashErreur"] = resultat.Message;

            return RedirectToPage(new
            {
                SearchNom,
                Categorie,
                PrixMax,
                UniquementEnStock
            });
        }
    }
}
