using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Pages.Client
{
    public class DeconnexionModel : PageModel
    {
        private readonly IClientService _clientService;

        public DeconnexionModel(IClientService clientService)
        {
            _clientService = clientService;
        }

        public IActionResult OnGet()
        {
            _clientService.Deconnecter();
            TempData["FlashSucces"] = "Vous avez été déconnecté.";
            return RedirectToPage("/Index");
        }

        public IActionResult OnPost()
        {
            _clientService.Deconnecter();
            TempData["FlashSucces"] = "Vous avez été déconnecté.";
            return RedirectToPage("/Index");
        }
    }
}
