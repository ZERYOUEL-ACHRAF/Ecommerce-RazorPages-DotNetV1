using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    /// <summary>
    /// Entité métier Produit.
    /// Larman (Information Expert) : encapsule la vérification et la mise à jour de son propre stock.
    /// </summary>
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

        [Required(ErrorMessage = "La catégorie est obligatoire.")]
        [StringLength(40, ErrorMessage = "La catégorie ne doit pas dépasser 40 caractères.")]
        [Display(Name = "Catégorie")]
        public string Categorie { get; set; } = "Général";

        [StringLength(300, ErrorMessage = "La description ne doit pas dépasser 300 caractères.")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [StringLength(300, ErrorMessage = "L'URL de l'image ne doit pas dépasser 300 caractères.")]
        [Display(Name = "Image (URL ou chemin)")]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Information Expert : vérifie si la quantité demandée est disponible en stock.
        /// </summary>
        public bool EstDisponible(int quantite = 1) => quantite > 0 && Stock >= quantite;

        /// <summary>
        /// Information Expert : décrémente le stock en garantissant l'invariant métier (Stock >= 0).
        /// </summary>
        public void RetirerDuStock(int quantite)
        {
            if (quantite <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantite), "La quantité doit être supérieure à zéro.");
            }

            if (Stock < quantite)
            {
                throw new InvalidOperationException($"Stock insuffisant pour le produit '{Nom}' (disponible : {Stock}, demandé : {quantite}).");
            }

            Stock -= quantite;
        }

        /// <summary>
        /// Information Expert : restaure une quantité dans le stock.
        /// </summary>
        public void RestaurerStock(int quantite)
        {
            if (quantite <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantite), "La quantité doit être supérieure à zéro.");
            }

            Stock = Math.Min(10000, Stock + quantite);
        }
    }
}