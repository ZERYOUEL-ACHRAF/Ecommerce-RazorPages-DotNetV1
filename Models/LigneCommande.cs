using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    /// <summary>
    /// Entité LigneCommande conservant l'instantané du prix et du nom au moment de l'achat.
    /// Larman (Information Expert) : calcule son sous-total.
    /// </summary>
    public class LigneCommande
    {
        public int Id { get; set; }

        public int CommandeId { get; set; }
        public Commande? Commande { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        [Required]
        [StringLength(30)]
        public string NomProduit { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }

        [Range(1, 10000)]
        public int Quantite { get; set; }

        public decimal CalculerSousTotal() => PrixUnitaire * Quantite;
    }
}
