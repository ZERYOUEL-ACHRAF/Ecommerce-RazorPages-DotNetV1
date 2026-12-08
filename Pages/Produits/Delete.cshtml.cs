using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Produits
{
    public class DeleteModel : PageModel
    {
        private readonly IProduitAdminService _produitAdminService;

        public DeleteModel(IProduitAdminService produitAdminService)
        {
            _produitAdminService = produitAdminService;
        }

        [BindProperty]
        public Produit Produit { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var produit = await _produitAdminService.ObtenirParIdAsync(id.Value);
            if (produit == null) return NotFound();

            Produit = produit;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            var produitId = id ?? Produit?.Id;
            if (produitId == null) return NotFound();

            var resultat = await _produitAdminService.SupprimerAsync(produitId.Value);
            TempData[resultat.Succes ? "FlashSucces" : "FlashErreur"] = resultat.Message;

            return RedirectToPage("./Index");
        }
    }
}
