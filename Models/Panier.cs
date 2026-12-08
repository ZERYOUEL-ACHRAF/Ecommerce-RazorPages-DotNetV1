using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    /// <summary>
    /// Entité métier Panier persistée en base de données.
    /// Larman (Creator) : crée et gère les instances de LignePanier qu'il contient.
    /// Larman (Information Expert) : calcule le total et le nombre total d'articles.
    /// </summary>
    public class Panier
    {
        public int Id { get; set; }

        public int? ClientId { get; set; }
        public Client? Client { get; set; }

        [StringLength(64)]
        public string? JetonSession { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        public DateTime DateMiseAJour { get; set; } = DateTime.UtcNow;

        public List<LignePanier> Lignes { get; set; } = new List<LignePanier>();

        [NotMapped]
        public bool EstVide => Lignes.Count == 0;

        public void AjouterArticle(Produit produit, int quantite)
        {
            if (produit == null) throw new ArgumentNullException(nameof(produit));
            if (quantite <= 0) throw new ArgumentOutOfRangeException(nameof(quantite), "La quantité doit être supérieure à zéro.");

            var ligneExistante = Lignes.FirstOrDefault(l => l.ProduitId == produit.Id);
            var quantiteTotaleDemandee = (ligneExistante?.Quantite ?? 0) + quantite;

            if (!produit.EstDisponible(quantiteTotaleDemandee))
            {
                throw new InvalidOperationException($"Stock insuffisant pour '{produit.Nom}' (disponible : {produit.Stock}).");
            }

            if (ligneExistante != null)
            {
                ligneExistante.Quantite = quantiteTotaleDemandee;
                ligneExistante.PrixUnitaire = produit.Prix;
                ligneExistante.StockDisponible = produit.Stock;
                ligneExistante.NomProduit = produit.Nom;
                ligneExistante.Categorie = produit.Categorie;
                ligneExistante.ImageUrl = produit.ImageUrl;
            }
            else
            {
                // Creator : Panier crée LignePanier car il l'agrège et possède ses données.
                Lignes.Add(new LignePanier
                {
                    ProduitId = produit.Id,
                    NomProduit = produit.Nom,
                    PrixUnitaire = produit.Prix,
                    Quantite = quantite,
                    StockDisponible = produit.Stock,
                    Categorie = produit.Categorie,
                    ImageUrl = produit.ImageUrl
                });
            }

            DateMiseAJour = DateTime.UtcNow;
        }

        public void ModifierQuantite(int produitId, int nouvelleQuantite, int stockDisponible)
        {
            var ligne = Lignes.FirstOrDefault(l => l.ProduitId == produitId);
            if (ligne == null) return;

            if (nouvelleQuantite <= 0)
            {
                Lignes.Remove(ligne);
                DateMiseAJour = DateTime.UtcNow;
                return;
            }

            if (nouvelleQuantite > stockDisponible)
            {
                throw new InvalidOperationException($"Quantité demandée ({nouvelleQuantite}) supérieure au stock disponible ({stockDisponible}).");
            }

            ligne.Quantite = nouvelleQuantite;
            ligne.StockDisponible = stockDisponible;
            DateMiseAJour = DateTime.UtcNow;
        }

        public void SupprimerArticle(int produitId)
        {
            if (Lignes.RemoveAll(l => l.ProduitId == produitId) > 0)
            {
                DateMiseAJour = DateTime.UtcNow;
            }
        }

        public void Vider()
        {
            Lignes.Clear();
            DateMiseAJour = DateTime.UtcNow;
        }

        public decimal CalculerTotal() => Lignes.Sum(l => l.CalculerSousTotal());

        public int CalculerNombreArticles() => Lignes.Sum(l => l.Quantite);
    }
}
