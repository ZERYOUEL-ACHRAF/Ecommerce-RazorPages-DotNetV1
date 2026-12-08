using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Panier
{
    /// <summary>
    /// Contrôleur Razor Pages pour la gestion du Panier.
    /// Larman (Controller) : orchestre IPanierService, IClientService et ICommandeService/ICalculateurFraisLivraison.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly IPanierService _panierService;
        private readonly IClientService _clientService;
        private readonly ICommandeService _commandeService;
        private readonly ICalculateurFraisLivraison _calculateurLivraison;

        public IndexModel(
            IPanierService panierService,
            IClientService clientService,
            ICommandeService commandeService,
            ICalculateurFraisLivraison calculateurLivraison)
        {
            _panierService = panierService;
            _clientService = clientService;
            _commandeService = commandeService;
            _calculateurLivraison = calculateurLivraison;
        }

        public Models.Panier Panier { get; private set; } = new();
        public decimal FraisLivraison { get; private set; }
        public string LibelleLivraison { get; private set; } = string.Empty;
        public decimal TotalEstime => Panier.CalculerTotal() + FraisLivraison;
        public bool EstClientConnecte => _clientService.ObtenirClientConnecteId().HasValue;

        public async Task OnGetAsync()
        {
            Panier = _panierService.ObtenirPanier();
            var clientId = _clientService.ObtenirClientConnecteId();
            var estPremiereCommande = await _commandeService.EstPremiereCommandeClientAsync(clientId);

            FraisLivraison = _calculateurLivraison.CalculerFrais(Panier, estPremiereCommande);
            LibelleLivraison = _calculateurLivraison.ObtenirLibelleRegle(Panier, estPremiereCommande);
        }

        public async Task<IActionResult> OnPostModifierQuantiteAsync(int produitId, int quantite)
        {
            var resultat = await _panierService.ModifierQuantiteAsync(produitId, quantite);
            TempData[resultat.Succes ? "FlashSucces" : "FlashErreur"] = resultat.Message;
            return RedirectToPage();
        }

        public IActionResult OnPostRetirer(int produitId)
        {
            var resultat = _panierService.RetirerDuPanier(produitId);
            TempData[resultat.Succes ? "FlashSucces" : "FlashErreur"] = resultat.Message;
            return RedirectToPage();
        }

        public IActionResult OnPostVider()
        {
            _panierService.ViderPanier();
            TempData["FlashSucces"] = "Votre panier a été vidé.";
            return RedirectToPage();
        }
    }
}
