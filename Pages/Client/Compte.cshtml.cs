using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Client
{
    public class CompteModel : PageModel
    {
        private readonly IClientService _clientService;
        private readonly ICommandeService _commandeService;

        public CompteModel(IClientService clientService, ICommandeService commandeService)
        {
            _clientService = clientService;
            _commandeService = commandeService;
        }

        public string Email { get; private set; } = string.Empty;
        public DateTime DateCreation { get; private set; }
        public int NombreCommandes { get; private set; }

        [BindProperty]
        [Required(ErrorMessage = "Le nom complet est obligatoire.")]
        [StringLength(60, MinimumLength = 2)]
        [Display(Name = "Nom complet")]
        public string NomComplet { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "L'adresse de livraison est obligatoire.")]
        [StringLength(150, MinimumLength = 4)]
        [Display(Name = "Adresse de livraison")]
        public string AdresseLivraison { get; set; } = string.Empty;

        [BindProperty]
        [StringLength(20)]
        [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var client = await _clientService.ObtenirClientConnecteAsync();
            if (client == null)
            {
                return RedirectToPage("/Client/Connexion", new { ReturnUrl = "/Client/Compte" });
            }

            ChargerInfosClient(client);
            NombreCommandes = (await _commandeService.ObtenirCommandesClientAsync(client.Id)).Count;
            return Page();
        }

        public async Task<IActionResult> OnPostMettreAJourAsync()
        {
            var client = await _clientService.ObtenirClientConnecteAsync();
            if (client == null)
            {
                return RedirectToPage("/Client/Connexion");
            }

            if (!ModelState.IsValid)
            {
                Email = client.Email;
                DateCreation = client.DateCreation;
                NombreCommandes = (await _commandeService.ObtenirCommandesClientAsync(client.Id)).Count;
                return Page();
            }

            var resultat = await _clientService.MettreAJourProfilAsync(client.Id, NomComplet, AdresseLivraison, Telephone);
            TempData[resultat.Succes ? "FlashSucces" : "FlashErreur"] = resultat.Message;
            return RedirectToPage();
        }

        private void ChargerInfosClient(Models.Client client)
        {
            Email = client.Email;
            DateCreation = client.DateCreation;
            NomComplet = client.NomComplet;
            AdresseLivraison = client.AdresseLivraison;
            Telephone = client.Telephone;
        }
    }
}
