using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Boutique
{
    /// <summary>
    /// Fiche détaillée d'un produit côté Client.
    /// </summary>
    public class DetailsModel : PageModel
    {
        private readonly IProduitCatalogueService _catalogueService;
        private readonly IPanierService _panierService;

        public DetailsModel(IProduitCatalogueService catalogueService, IPanierService panierService)
        {
            _catalogueService = catalogueService;
            _panierService = panierService;
        }

        public Produit Produit { get; private set; } = default!;

        [BindProperty]
        public int Quantite { get; set; } = 1;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var produit = await _catalogueService.ObtenirParIdAsync(id.Value);
            if (produit == null) return NotFound();

            Produit = produit;
            return Page();
        }

        public async Task<IActionResult> OnPostAjouterAuPanierAsync(int id, string? action = null)
        {
            var produit = await _catalogueService.ObtenirParIdAsync(id);
            if (produit == null) return NotFound();

            var resultat = await _panierService.AjouterAuPanierAsync(id, Quantite);
            TempData[resultat.Succes ? "FlashSucces" : "FlashErreur"] = resultat.Message;

            if (resultat.Succes && action == "commander")
            {
                return RedirectToPage("/Panier/Index");
            }

            return RedirectToPage(new { id });
        }
    }
}
