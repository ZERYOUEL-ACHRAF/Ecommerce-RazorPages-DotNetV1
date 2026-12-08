using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Client
{
    public class InscriptionModel : PageModel
    {
        private readonly IClientService _clientService;

        public InscriptionModel(IClientService clientService)
        {
            _clientService = clientService;
        }

        [BindProperty]
        [Required(ErrorMessage = "Le nom complet est obligatoire.")]
        [StringLength(60, MinimumLength = 2)]
        [Display(Name = "Nom complet")]
        public string NomComplet { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "L'e-mail est obligatoire.")]
        [EmailAddress(ErrorMessage = "Format d'e-mail invalide.")]
        [StringLength(100)]
        [Display(Name = "Adresse e-mail")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string MotDePasse { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Veuillez confirmer le mot de passe.")]
        [DataType(DataType.Password)]
        [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe ne correspondent pas.")]
        [Display(Name = "Confirmer le mot de passe")]
        public string ConfirmationMotDePasse { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "L'adresse de livraison est obligatoire.")]
        [StringLength(150, MinimumLength = 4)]
        [Display(Name = "Adresse de livraison")]
        public string AdresseLivraison { get; set; } = string.Empty;

        [BindProperty]
        [StringLength(20)]
        [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
        [Display(Name = "Téléphone (optionnel)")]
        public string? Telephone { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public IActionResult OnGet()
        {
            if (_clientService.ObtenirClientConnecteId().HasValue)
            {
                return RedirectToPage("/Client/Compte");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var resultat = await _clientService.InscrireAsync(
                NomComplet,
                Email,
                MotDePasse,
                AdresseLivraison,
                Telephone);

            if (!resultat.Succes)
            {
                ModelState.AddModelError(string.Empty, resultat.Message);
                return Page();
            }

            TempData["FlashSucces"] = resultat.Message;
            if (!string.IsNullOrWhiteSpace(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            {
                return LocalRedirect(ReturnUrl);
            }

            return RedirectToPage("/Index");
        }
    }
}
