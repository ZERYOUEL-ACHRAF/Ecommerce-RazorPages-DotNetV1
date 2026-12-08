using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;

namespace WebApplication1.Repositories
{
    /// <summary>
    /// Implémentation EF Core du dépôt Client.
    /// Larman (Pure Fabrication) + SOLID (SRP, DIP).
    /// </summary>
    public class EfClientRepository : IClientRepository
    {
        private readonly ApplicationDbContext _context;

        public EfClientRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Client?> ObtenirParIdAsync(int id)
        {
            return await _context.Clients.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Client?> ObtenirParEmailAsync(string email)
        {
            var emailNormalise = email.Trim().ToLowerInvariant();
            return await _context.Clients
                .FirstOrDefaultAsync(c => c.Email.ToLower() == emailNormalise);
        }

        public async Task<bool> EmailExisteAsync(string email)
        {
            var emailNormalise = email.Trim().ToLowerInvariant();
            return await _context.Clients
                .AnyAsync(c => c.Email.ToLower() == emailNormalise);
        }

        public async Task AjouterAsync(Client client)
        {
            client.Email = client.Email.Trim().ToLowerInvariant();
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
        }

        public async Task MettreAJourAsync(Client client)
        {
            client.Email = client.Email.Trim().ToLowerInvariant();
            if (_context.Entry(client).State == EntityState.Detached)
            {
                _context.Clients.Update(client);
            }
            await _context.SaveChangesAsync();
        }
    }
}
