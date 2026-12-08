using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Repositories
{
    /// <summary>
    /// Stockage du panier dans la base de données SQL Server via EF Core.
    /// Larman (Pure Fabrication &amp; Protected Variations) : implémente IPanierStorage sans modifier PanierService.
    /// Associe le panier au Client connecté (ClientId), ou à un jeton de session temporaire pour les visiteurs anonymes
    /// avec fusion automatique lors de la connexion/inscription.
    /// </summary>
    public class EfPanierStorage : IPanierStorage
    {
        private const string CleSessionJetonPanier = "ECOMMERCE_PANIER_JETON";

        private readonly ApplicationDbContext _context;
        private readonly IClientSessionService _clientSessionService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EfPanierStorage(
            ApplicationDbContext context,
            IClientSessionService clientSessionService,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _clientSessionService = clientSessionService;
            _httpContextAccessor = httpContextAccessor;
        }

        public Panier Charger()
        {
            var clientId = _clientSessionService.ObtenirClientId();
            var jeton = ObtenirJetonSession();

            if (clientId.HasValue)
            {
                if (!string.IsNullOrEmpty(jeton))
                {
                    FusionnerPanierAnonymeSiPresent(clientId.Value, jeton);
                    EffacerJetonSession();
                }

                var panierClient = _context.Paniers
                    .AsNoTracking()
                    .Include(p => p.Lignes)
                    .ThenInclude(l => l.Produit)
                    .FirstOrDefault(p => p.ClientId == clientId.Value);

                return panierClient != null
                    ? ClonerPourLecture(panierClient)
                    : new Panier { ClientId = clientId.Value };
            }

            if (string.IsNullOrEmpty(jeton))
            {
                return new Panier();
            }

            var panierAnonyme = _context.Paniers
                .AsNoTracking()
                .Include(p => p.Lignes)
                .ThenInclude(l => l.Produit)
                .FirstOrDefault(p => p.JetonSession == jeton && p.ClientId == null);

            return panierAnonyme != null
                ? ClonerPourLecture(panierAnonyme)
                : new Panier { JetonSession = jeton };
        }

        public void Sauvegarder(Panier panier)
        {
            var clientId = _clientSessionService.ObtenirClientId();
            var jeton = clientId.HasValue ? null : ObtenirOuCreerJetonSession();

            if (!clientId.HasValue && string.IsNullOrEmpty(jeton))
            {
                return;
            }

            var dbPanier = ChargerEntiteSuivie(clientId, jeton);

            if (panier.Lignes.Count == 0)
            {
                if (dbPanier != null)
                {
                    _context.Paniers.Remove(dbPanier);
                    _context.SaveChanges();
                    DetacherEntite(dbPanier);
                }
                return;
            }

            if (dbPanier == null)
            {
                dbPanier = new Panier
                {
                    ClientId = clientId,
                    JetonSession = jeton,
                    DateCreation = DateTime.UtcNow,
                    DateMiseAJour = DateTime.UtcNow
                };
                _context.Paniers.Add(dbPanier);
            }
            else
            {
                dbPanier.DateMiseAJour = DateTime.UtcNow;
            }

            SynchroniserLignes(dbPanier, panier.Lignes);
            _context.SaveChanges();
            DetacherEntite(dbPanier);
        }

        public void Supprimer()
        {
            var clientId = _clientSessionService.ObtenirClientId();
            var jeton = ObtenirJetonSession();

            if (clientId.HasValue)
            {
                var panierClient = ChargerEntiteSuivie(clientId, null);
                if (panierClient != null)
                {
                    _context.Paniers.Remove(panierClient);
                    _context.SaveChanges();
                    DetacherEntite(panierClient);
                }
            }

            if (!string.IsNullOrEmpty(jeton))
            {
                var panierAnonyme = ChargerEntiteSuivie(null, jeton);
                if (panierAnonyme != null)
                {
                    _context.Paniers.Remove(panierAnonyme);
                    _context.SaveChanges();
                    DetacherEntite(panierAnonyme);
                }
                EffacerJetonSession();
            }
        }

        private Panier? ChargerEntiteSuivie(int? clientId, string? jeton)
        {
            if (clientId.HasValue)
            {
                return _context.Paniers
                    .Include(p => p.Lignes)
                    .FirstOrDefault(p => p.ClientId == clientId.Value);
            }

            if (!string.IsNullOrEmpty(jeton))
            {
                return _context.Paniers
                    .Include(p => p.Lignes)
                    .FirstOrDefault(p => p.JetonSession == jeton && p.ClientId == null);
            }

            return null;
        }

        private void FusionnerPanierAnonymeSiPresent(int clientId, string jeton)
        {
            var panierAnonyme = _context.Paniers
                .Include(p => p.Lignes)
                .FirstOrDefault(p => p.JetonSession == jeton && p.ClientId == null);

            if (panierAnonyme == null)
            {
                return;
            }

            var panierClient = _context.Paniers
                .Include(p => p.Lignes)
                .FirstOrDefault(p => p.ClientId == clientId);

            if (panierClient == null)
            {
                panierAnonyme.ClientId = clientId;
                panierAnonyme.JetonSession = null;
                panierAnonyme.DateMiseAJour = DateTime.UtcNow;
                _context.SaveChanges();
                DetacherEntite(panierAnonyme);
                return;
            }

            var produitIds = panierAnonyme.Lignes.Select(l => l.ProduitId).Distinct().ToList();
            var produitsParId = _context.Produits
                .AsNoTracking()
                .Where(p => produitIds.Contains(p.Id))
                .ToDictionary(p => p.Id);

            foreach (var ligneAnon in panierAnonyme.Lignes)
            {
                if (!produitsParId.TryGetValue(ligneAnon.ProduitId, out var produit) || produit.Stock <= 0)
                {
                    continue;
                }

                var ligneExistante = panierClient.Lignes.FirstOrDefault(l => l.ProduitId == ligneAnon.ProduitId);
                if (ligneExistante != null)
                {
                    ligneExistante.Quantite = Math.Min(produit.Stock, ligneExistante.Quantite + ligneAnon.Quantite);
                    ligneExistante.NomProduit = produit.Nom;
                    ligneExistante.PrixUnitaire = produit.Prix;
                    ligneExistante.StockDisponible = produit.Stock;
                    ligneExistante.Categorie = produit.Categorie;
                    ligneExistante.ImageUrl = produit.ImageUrl;
                }
                else
                {
                    panierClient.Lignes.Add(new LignePanier
                    {
                        ProduitId = produit.Id,
                        NomProduit = produit.Nom,
                        PrixUnitaire = produit.Prix,
                        Quantite = Math.Min(produit.Stock, ligneAnon.Quantite),
                        StockDisponible = produit.Stock,
                        Categorie = produit.Categorie,
                        ImageUrl = produit.ImageUrl
                    });
                }
            }

            panierClient.DateMiseAJour = DateTime.UtcNow;
            _context.Paniers.Remove(panierAnonyme);
            _context.SaveChanges();
            DetacherEntite(panierAnonyme);
            DetacherEntite(panierClient);
        }

        private void SynchroniserLignes(Panier dbPanier, List<LignePanier> lignesSouhaitees)
        {
            var produitIdsSouhaites = lignesSouhaitees.Select(l => l.ProduitId).ToHashSet();
            var aSupprimer = dbPanier.Lignes
                .Where(l => !produitIdsSouhaites.Contains(l.ProduitId))
                .ToList();

            foreach (var ligneSuppr in aSupprimer)
            {
                dbPanier.Lignes.Remove(ligneSuppr);
                if (_context.Entry(ligneSuppr).State != EntityState.Added)
                {
                    _context.LignesPanier.Remove(ligneSuppr);
                }
            }

            foreach (var ligneSource in lignesSouhaitees)
            {
                var existante = dbPanier.Lignes.FirstOrDefault(l => l.ProduitId == ligneSource.ProduitId);
                if (existante != null)
                {
                    existante.NomProduit = ligneSource.NomProduit;
                    existante.PrixUnitaire = ligneSource.PrixUnitaire;
                    existante.Quantite = ligneSource.Quantite;
                    existante.StockDisponible = ligneSource.StockDisponible;
                    existante.Categorie = ligneSource.Categorie;
                    existante.ImageUrl = ligneSource.ImageUrl;
                }
                else
                {
                    dbPanier.Lignes.Add(new LignePanier
                    {
                        ProduitId = ligneSource.ProduitId,
                        NomProduit = ligneSource.NomProduit,
                        PrixUnitaire = ligneSource.PrixUnitaire,
                        Quantite = ligneSource.Quantite,
                        StockDisponible = ligneSource.StockDisponible,
                        Categorie = ligneSource.Categorie,
                        ImageUrl = ligneSource.ImageUrl
                    });
                }
            }
        }

        private void DetacherEntite(Panier panier)
        {
            foreach (var ligne in panier.Lignes.ToList())
            {
                _context.Entry(ligne).State = EntityState.Detached;
            }
            _context.Entry(panier).State = EntityState.Detached;
        }

        private static Panier ClonerPourLecture(Panier source)
        {
            return new Panier
            {
                Id = source.Id,
                ClientId = source.ClientId,
                JetonSession = source.JetonSession,
                DateCreation = source.DateCreation,
                DateMiseAJour = source.DateMiseAJour,
                Lignes = source.Lignes
                    .Select(l => new LignePanier
                    {
                        Id = l.Id,
                        PanierId = l.PanierId,
                        ProduitId = l.ProduitId,
                        NomProduit = l.Produit?.Nom ?? l.NomProduit,
                        PrixUnitaire = l.Produit?.Prix ?? l.PrixUnitaire,
                        Quantite = l.Quantite,
                        StockDisponible = l.Produit?.Stock ?? l.StockDisponible,
                        Categorie = l.Produit?.Categorie ?? l.Categorie,
                        ImageUrl = l.Produit != null ? l.Produit.ImageUrl : l.ImageUrl
                    })
                    .ToList()
            };
        }

        private string? ObtenirJetonSession()
        {
            return _httpContextAccessor.HttpContext?.Session?.GetString(CleSessionJetonPanier);
        }

        private string? ObtenirOuCreerJetonSession()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null)
            {
                return null;
            }

            var jeton = session.GetString(CleSessionJetonPanier);
            if (string.IsNullOrWhiteSpace(jeton))
            {
                jeton = Guid.NewGuid().ToString("N");
                session.SetString(CleSessionJetonPanier, jeton);
            }

            return jeton;
        }

        private void EffacerJetonSession()
        {
            _httpContextAccessor.HttpContext?.Session?.Remove(CleSessionJetonPanier);
        }
    }
}
