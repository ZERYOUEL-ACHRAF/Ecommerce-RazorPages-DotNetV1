using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;

namespace WebApplication1.Repositories
{
    /// <summary>
    /// Implémentation EF Core du dépôt Produit.
    /// Larman (Pure Fabrication) : isole la logique d'accès aux données SQL Server.
    /// </summary>
    public class EfProduitRepository : IProduitRepository
    {
        private readonly ApplicationDbContext _context;

        public EfProduitRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IList<Produit>> RechercherAsync(ProduitCritereRecherche critere)
        {
            var requete = _context.Produits.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(critere.SearchNom))
            {
                var terme = critere.SearchNom.Trim();
                requete = requete.Where(p =>
                    p.Nom.Contains(terme) ||
                    p.Categorie.Contains(terme) ||
                    (p.Description != null && p.Description.Contains(terme)));
            }

            if (!string.IsNullOrWhiteSpace(critere.Categorie))
            {
                var categorie = critere.Categorie.Trim();
                requete = requete.Where(p => p.Categorie == categorie);
            }

            if (critere.PrixMax.HasValue)
            {
                requete = requete.Where(p => p.Prix <= critere.PrixMax.Value);
            }

            if (critere.UniquementEnStock || critere.EtatStock == "en_stock")
            {
                requete = requete.Where(p => p.Stock > 0);
            }
            else if (critere.EtatStock == "rupture")
            {
                requete = requete.Where(p => p.Stock == 0);
            }

            return await requete.OrderBy(p => p.Id).ToListAsync();
        }

        public async Task<IList<Produit>> ObtenirEnVedetteAsync(int nombre)
        {
            return await _context.Produits
                .AsNoTracking()
                .Where(p => p.Stock > 0)
                .OrderByDescending(p => p.Id)
                .Take(nombre)
                .ToListAsync();
        }

        public async Task<IList<string>> ObtenirCategoriesAsync()
        {
            return await _context.Produits
                .AsNoTracking()
                .Select(p => p.Categorie)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<Produit?> ObtenirParIdAsync(int id)
        {
            return await _context.Produits.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AjouterAsync(Produit produit)
        {
            _context.Produits.Add(produit);
            await _context.SaveChangesAsync();
        }

        public async Task MettreAJourAsync(Produit produit)
        {
            var suivi = _context.Produits.Local.FirstOrDefault(p => p.Id == produit.Id);
            if (suivi != null && !ReferenceEquals(suivi, produit))
            {
                _context.Entry(suivi).CurrentValues.SetValues(produit);
            }
            else if (_context.Entry(produit).State == EntityState.Detached)
            {
                _context.Produits.Update(produit);
            }

            await _context.SaveChangesAsync();
        }

        public async Task SupprimerAsync(Produit produit)
        {
            _context.Produits.Remove(produit);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EstUtiliseDansCommandeAsync(int produitId)
        {
            return await _context.LignesCommande.AnyAsync(l => l.ProduitId == produitId);
        }
    }
}
