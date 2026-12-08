using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    /// <summary>
    /// Entité Commande.
    /// Larman (Creator) : crée ses LigneCommande à partir d'un Produit et d'une quantité.
    /// Larman (Information Expert) : calcule le sous-total et le total global de la commande.
    /// </summary>
    public class Commande
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string NumeroCommande { get; set; } = string.Empty;

        public int ClientId { get; set; }
        public Client? Client { get; set; }

        public DateTime DateCommande { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(150)]
        [Display(Name = "Adresse de livraison")]
        public string AdresseLivraison { get; set; } = string.Empty;

        public StatutCommande Statut { get; set; } = StatutCommande.Confirmee;

        [Column(TypeName = "decimal(18,2)")]
        public decimal FraisLivraison { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public List<LigneCommande> Lignes { get; set; } = new List<LigneCommande>();

        public void AjouterLigne(Produit produit, int quantite)
        {
            if (produit == null) throw new ArgumentNullException(nameof(produit));
            if (quantite <= 0) throw new ArgumentOutOfRangeException(nameof(quantite), "La quantité doit être supérieure à zéro.");

            // Creator : Commande instancie LigneCommande qu'elle contient.
            Lignes.Add(new LigneCommande
            {
                ProduitId = produit.Id,
                NomProduit = produit.Nom,
                PrixUnitaire = produit.Prix,
                Quantite = quantite
            });

            RecalculerTotal();
        }

        public void DefinirFraisLivraison(decimal fraisLivraison)
        {
            if (fraisLivraison < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fraisLivraison), "Les frais de livraison ne peuvent pas être négatifs.");
            }

            FraisLivraison = fraisLivraison;
            RecalculerTotal();
        }

        public decimal CalculerSousTotalArticles() => Lignes.Sum(l => l.CalculerSousTotal());

        public decimal CalculerTotal() => CalculerSousTotalArticles() + FraisLivraison;

        public void RecalculerTotal()
        {
            Total = CalculerTotal();
        }

        public void ChangerStatut(StatutCommande nouveauStatut)
        {
            Statut = nouveauStatut;
        }
    }
}
