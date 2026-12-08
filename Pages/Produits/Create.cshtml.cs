using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Produits
{
    public class CreateModel : PageModel
    {
        private readonly IProduitAdminService _produitAdminService;

        public CreateModel(IProduitAdminService produitAdminService)
        {
            _produitAdminService = produitAdminService;
        }

        [BindProperty]
        public Produit Produit { get; set; } = new Produit();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var resultat = await _produitAdminService.CreerAsync(Produit);
            TempData[resultat.Succes ? "FlashSucces" : "FlashErreur"] = resultat.Message;

            return RedirectToPage("./Index");
        }
    }
}
