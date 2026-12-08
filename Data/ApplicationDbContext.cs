using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Produit> Produits => Set<Produit>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Commande> Commandes => Set<Commande>();
        public DbSet<LigneCommande> LignesCommande => Set<LigneCommande>();
        public DbSet<Panier> Paniers => Set<Panier>();
        public DbSet<LignePanier> LignesPanier => Set<LignePanier>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Produit>(entity =>
            {
                entity.Property(p => p.Categorie)
                    .HasDefaultValue("Général");
            });

            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasIndex(c => c.Email)
                    .IsUnique();
            });

            modelBuilder.Entity<Commande>(entity =>
            {
                entity.HasIndex(c => c.NumeroCommande)
                    .IsUnique();

                entity.HasOne(c => c.Client)
                    .WithMany(cl => cl.Commandes)
                    .HasForeignKey(c => c.ClientId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<LigneCommande>(entity =>
            {
                entity.HasOne(l => l.Commande)
                    .WithMany(c => c.Lignes)
                    .HasForeignKey(l => l.CommandeId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(l => l.Produit)
                    .WithMany()
                    .HasForeignKey(l => l.ProduitId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Panier>(entity =>
            {
                entity.HasIndex(p => p.ClientId)
                    .IsUnique()
                    .HasFilter("[ClientId] IS NOT NULL");

                entity.HasIndex(p => p.JetonSession)
                    .IsUnique()
                    .HasFilter("[JetonSession] IS NOT NULL");

                entity.HasOne(p => p.Client)
                    .WithOne(c => c.Panier)
                    .HasForeignKey<Panier>(p => p.ClientId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<LignePanier>(entity =>
            {
                entity.HasOne(l => l.Panier)
                    .WithMany(p => p.Lignes)
                    .HasForeignKey(l => l.PanierId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(l => l.Produit)
                    .WithMany()
                    .HasForeignKey(l => l.ProduitId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
