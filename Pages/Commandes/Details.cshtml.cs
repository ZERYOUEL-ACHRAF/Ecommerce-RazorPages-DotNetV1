using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Commandes
{
    public class DetailsModel : PageModel
    {
        private readonly IClientService _clientService;
        private readonly ICommandeService _commandeService;

        public DetailsModel(IClientService clientService, ICommandeService commandeService)
        {
            _clientService = clientService;
            _commandeService = commandeService;
        }

        public Commande Commande { get; private set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var client = await _clientService.ObtenirClientConnecteAsync();
            if (client == null)
            {
                return RedirectToPage("/Client/Connexion", new { ReturnUrl = $"/Commandes/Details?id={id}" });
            }

            var commande = await _commandeService.ObtenirDetailsCommandeAsync(id.Value, client.Id);
            if (commande == null) return NotFound();

            Commande = commande;
            return Page();
        }
    }
}
