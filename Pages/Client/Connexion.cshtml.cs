using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Client
{
    public class ConnexionModel : PageModel
    {
        private readonly IClientService _clientService;

        public ConnexionModel(IClientService clientService)
        {
            _clientService = clientService;
        }

        [BindProperty]
        [Required(ErrorMessage = "L'e-mail est obligatoire.")]
        [EmailAddress(ErrorMessage = "Format d'e-mail invalide.")]
        [Display(Name = "Adresse e-mail")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string MotDePasse { get; set; } = string.Empty;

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

            var resultat = await _clientService.AuthentifierAsync(Email, MotDePasse);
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
