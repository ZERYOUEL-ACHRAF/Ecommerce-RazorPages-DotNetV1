using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Produit
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du produit est obligatoire.")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 30 caractères.")]
        [Display(Name = "Nom du produit")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prix est obligatoire.")]
        [Range(0.01, 999999.99, ErrorMessage = "Le prix doit être supérieur à 0.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "Le stock est obligatoire.")]
        [Range(0, 10000, ErrorMessage = "Le stock doit être compris entre 0 et 10 000.")]
        public int Stock { get; set; }
    }
}