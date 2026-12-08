using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Admin
{
    public class CommandesModel : PageModel
    {
        private readonly ICommandeService _commandeService;

        public CommandesModel(ICommandeService commandeService)
        {
            _commandeService = commandeService;
        }

        public IList<Commande> Commandes { get; private set; } = new List<Commande>();

        public async Task OnGetAsync()
        {
            Commandes = await _commandeService.ObtenirToutesCommandesAsync();
        }

        public async Task<IActionResult> OnPostChangerStatutAsync(int commandeId, StatutCommande nouveauStatut)
        {
            var resultat = await _commandeService.ChangerStatutAsync(commandeId, nouveauStatut);
            TempData[resultat.Succes ? "FlashSucces" : "FlashErreur"] = resultat.Message;
            return RedirectToPage();
        }
    }
}
