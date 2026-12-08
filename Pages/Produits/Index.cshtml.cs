using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Produits
{
    /// <summary>
    /// Contrôleur Admin : liste et filtrage des produits.
    /// SOLID (DIP, ISP) : dépend uniquement de IProduitAdminService.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly IProduitAdminService _produitAdminService;

        public IndexModel(IProduitAdminService produitAdminService)
        {
            _produitAdminService = produitAdminService;
        }

        public IList<Produit> Produits { get; private set; } = new List<Produit>();

        [BindProperty(SupportsGet = true)]
        public string? SearchNom { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Categorie { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? PrixMax { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? EtatStock { get; set; }

        public async Task OnGetAsync()
        {
            Produits = await _produitAdminService.ObtenirTousAsync(new ProduitCritereRecherche
            {
                SearchNom = SearchNom,
                Categorie = Categorie,
                PrixMax = PrixMax,
                EtatStock = EtatStock
            });
        }
    }
}
