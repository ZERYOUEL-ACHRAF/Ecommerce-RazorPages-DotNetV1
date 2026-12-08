using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Produits
{
    public class EditModel : PageModel
    {
        private readonly IProduitAdminService _produitAdminService;

        public EditModel(IProduitAdminService produitAdminService)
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

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var resultat = await _produitAdminService.ModifierAsync(Produit);
            if (!resultat.Succes)
            {
                return NotFound();
            }

            TempData["FlashSucces"] = resultat.Message;
            return RedirectToPage("./Index");
        }
    }
}
