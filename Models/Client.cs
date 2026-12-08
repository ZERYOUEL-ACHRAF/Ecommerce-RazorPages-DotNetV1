using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    /// <summary>
    /// Entité métier Client.
    /// SRP : représente uniquement les informations d'identité et de livraison du client.
    /// </summary>
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom complet est obligatoire.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 60 caractères.")]
        [Display(Name = "Nom complet")]
        public string NomComplet { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
        [EmailAddress(ErrorMessage = "Format d'e-mail invalide.")]
        [StringLength(100)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string MotDePasseHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse de livraison est obligatoire.")]
        [StringLength(150, MinimumLength = 4, ErrorMessage = "L'adresse doit contenir entre 4 et 150 caractères.")]
        [Display(Name = "Adresse de livraison")]
        public string AdresseLivraison { get; set; } = "Maroc";

        [StringLength(20)]
        [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        public ICollection<Commande> Commandes { get; set; } = new List<Commande>();

        public Panier? Panier { get; set; }

        /// <summary>
        /// Information Expert : extrait le prénom pour l'affichage personnalisé dans l'en-tête.
        /// </summary>
        public string ObtenirPrenom()
        {
            if (string.IsNullOrWhiteSpace(NomComplet))
            {
                return "Client";
            }

            var parties = NomComplet.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parties.Length > 0 ? parties[0] : NomComplet;
        }
    }
}
