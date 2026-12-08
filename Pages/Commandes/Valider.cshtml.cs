using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Commandes
{
    public class ValiderModel : PageModel
    {
        private readonly IClientService _clientService;
        private readonly IPanierService _panierService;
        private readonly ICommandeService _commandeService;
        private readonly ICalculateurFraisLivraison _calculateurLivraison;

        public ValiderModel(
            IClientService clientService,
            IPanierService panierService,
            ICommandeService commandeService,
            ICalculateurFraisLivraison calculateurLivraison)
        {
            _clientService = clientService;
            _panierService = panierService;
            _commandeService = commandeService;
            _calculateurLivraison = calculateurLivraison;
        }

        public Models.Panier Panier { get; private set; } = new();
        public decimal FraisLivraison { get; private set; }
        public string LibelleLivraison { get; private set; } = string.Empty;
        public decimal TotalGlobal => Panier.CalculerTotal() + FraisLivraison;
        public string NomClient { get; private set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "L'adresse de livraison est obligatoire.")]
        [StringLength(150, MinimumLength = 4)]
        [Display(Name = "Adresse de livraison")]
        public string AdresseLivraison { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            var client = await _clientService.ObtenirClientConnecteAsync();
            if (client == null)
            {
                return RedirectToPage("/Client/Connexion", new { ReturnUrl = "/Commandes/Valider" });
            }

            Panier = _panierService.ObtenirPanier();
            if (Panier.EstVide)
            {
                TempData["FlashErreur"] = "Votre panier est vide.";
                return RedirectToPage("/Panier/Index");
            }

            NomClient = client.NomComplet;
            AdresseLivraison = client.AdresseLivraison;
            await CalculerLivraisonAsync(client.Id);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var client = await _clientService.ObtenirClientConnecteAsync();
            if (client == null)
            {
                return RedirectToPage("/Client/Connexion", new { ReturnUrl = "/Commandes/Valider" });
            }

            Panier = _panierService.ObtenirPanier();
            if (Panier.EstVide)
            {
                TempData["FlashErreur"] = "Votre panier est vide.";
                return RedirectToPage("/Panier/Index");
            }

            if (!ModelState.IsValid)
            {
                NomClient = client.NomComplet;
                await CalculerLivraisonAsync(client.Id);
                return Page();
            }

            var resultat = await _commandeService.PasserCommandeAsync(client.Id, AdresseLivraison);
            if (!resultat.Succes || resultat.Donnee == null)
            {
                ModelState.AddModelError(string.Empty, resultat.Message);
                NomClient = client.NomComplet;
                await CalculerLivraisonAsync(client.Id);
                return Page();
            }

            TempData["FlashSucces"] = resultat.Message;
            return RedirectToPage("/Commandes/Details", new { id = resultat.Donnee.Id });
        }

        private async Task CalculerLivraisonAsync(int clientId)
        {
            var estPremiere = await _commandeService.EstPremiereCommandeClientAsync(clientId);
            FraisLivraison = _calculateurLivraison.CalculerFrais(Panier, estPremiere);
            LibelleLivraison = _calculateurLivraison.ObtenirLibelleRegle(Panier, estPremiere);
        }
    }
}
