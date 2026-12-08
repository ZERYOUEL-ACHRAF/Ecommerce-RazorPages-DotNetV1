using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    /// <summary>
    /// Entité LignePanier persistée en base de données.
    /// Larman (Information Expert) : calcule son propre sous-total à partir de sa quantité et de son prix.
    /// </summary>
    public class LignePanier
    {
        public int Id { get; set; }

        public int PanierId { get; set; }
        public Panier? Panier { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        [Required]
        [StringLength(30)]
        public string NomProduit { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }

        [Range(1, 10000)]
        public int Quantite { get; set; }

        public int StockDisponible { get; set; }

        [Required]
        [StringLength(40)]
        public string Categorie { get; set; } = "Général";

        [StringLength(300)]
        public string? ImageUrl { get; set; }

        public decimal CalculerSousTotal() => PrixUnitaire * Quantite;
    }
}
