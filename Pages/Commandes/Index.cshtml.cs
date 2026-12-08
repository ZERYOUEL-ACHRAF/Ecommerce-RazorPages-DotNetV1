using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Commandes
{
    public class IndexModel : PageModel
    {
        private readonly IClientService _clientService;
        private readonly ICommandeService _commandeService;

        public IndexModel(IClientService clientService, ICommandeService commandeService)
        {
            _clientService = clientService;
            _commandeService = commandeService;
        }

        public IList<Commande> Commandes { get; private set; } = new List<Commande>();

        public async Task<IActionResult> OnGetAsync()
        {
            var client = await _clientService.ObtenirClientConnecteAsync();
            if (client == null)
            {
                return RedirectToPage("/Client/Connexion", new { ReturnUrl = "/Commandes/Index" });
            }

            Commandes = await _commandeService.ObtenirCommandesClientAsync(client.Id);
            return Page();
        }
    }
}
