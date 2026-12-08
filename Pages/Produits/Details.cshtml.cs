using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Produits
{
    public class DetailsModel : PageModel
    {
        private readonly IProduitAdminService _produitAdminService;

        public DetailsModel(IProduitAdminService produitAdminService)
        {
            _produitAdminService = produitAdminService;
        }

        public Produit Produit { get; private set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var produit = await _produitAdminService.ObtenirParIdAsync(id.Value);
            if (produit == null) return NotFound();

            Produit = produit;
            return Page();
        }
    }
}
