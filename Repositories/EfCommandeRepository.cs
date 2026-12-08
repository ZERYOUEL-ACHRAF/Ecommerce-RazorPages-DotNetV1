using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;

namespace WebApplication1.Repositories
{
    /// <summary>
    /// Implémentation EF Core du dépôt Commande.
    /// Larman (Pure Fabrication) + SOLID (SRP, DIP).
    /// </summary>
    public class EfCommandeRepository : ICommandeRepository
    {
        private readonly ApplicationDbContext _context;

        public EfCommandeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Commande?> ObtenirParIdAvecDetailsAsync(int id)
        {
            return await _context.Commandes
                .Include(c => c.Client)
                .Include(c => c.Lignes)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IList<Commande>> ObtenirParClientAsync(int clientId)
        {
            return await _context.Commandes
                .AsNoTracking()
                .Include(c => c.Lignes)
                .Where(c => c.ClientId == clientId)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();
        }

        public async Task<IList<Commande>> ObtenirToutesAsync()
        {
            return await _context.Commandes
                .AsNoTracking()
                .Include(c => c.Client)
                .Include(c => c.Lignes)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();
        }

        public async Task<bool> ClientADejaCommandeAsync(int clientId)
        {
            return await _context.Commandes.AnyAsync(c => c.ClientId == clientId);
        }

        public async Task AjouterAsync(Commande commande)
        {
            _context.Commandes.Add(commande);
            await _context.SaveChangesAsync();
        }

        public async Task MettreAJourAsync(Commande commande)
        {
            if (_context.Entry(commande).State == EntityState.Detached)
            {
                _context.Commandes.Update(commande);
            }
            await _context.SaveChangesAsync();
        }
    }
}
