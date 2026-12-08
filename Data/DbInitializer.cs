using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Data
{
    /// <summary>
    /// Initialisation et jeu de données de démonstration (Pure Fabrication).
    /// </summary>
    public static class DbInitializer
    {
        public static async Task InitialiserAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;
            var logger = provider.GetRequiredService<ILogger<ApplicationDbContext>>();

            try
            {
                var context = provider.GetRequiredService<ApplicationDbContext>();
                await context.Database.MigrateAsync();

                if (!await context.Produits.AnyAsync())
                {
                    context.Produits.AddRange(
                        new Produit
                        {
                            Nom = "Casque Bluetooth ANC",
                            Prix = 499.00m,
                            Stock = 18,
                            Categorie = "High-Tech",
                            Description = "Casque sans fil à réduction active de bruit, autonomie 30h et charge rapide USB-C.",
                            ImageUrl = "/images/products/casque.svg"
                        },
                        new Produit
                        {
                            Nom = "Clavier Mécanique RGB",
                            Prix = 349.00m,
                            Stock = 14,
                            Categorie = "High-Tech",
                            Description = "Clavier compact AZERTY à switchs tactiles silencieux et rétroéclairage personnalisable.",
                            ImageUrl = "/images/products/clavier.svg"
                        },
                        new Produit
                        {
                            Nom = "Montre Connectée Sport",
                            Prix = 599.00m,
                            Stock = 9,
                            Categorie = "High-Tech",
                            Description = "Suivi cardiaque, GPS intégré, étanche 5 ATM et notifications intelligentes.",
                            ImageUrl = "/images/products/montre.svg"
                        },
                        new Produit
                        {
                            Nom = "Veste Polaire Hiver",
                            Prix = 279.00m,
                            Stock = 22,
                            Categorie = "Mode",
                            Description = "Veste chaude respirante idéale pour l'hiver, coupe moderne et poches zippées.",
                            ImageUrl = "/images/products/veste.svg"
                        },
                        new Produit
                        {
                            Nom = "Chaussures Running Pro",
                            Prix = 450.00m,
                            Stock = 12,
                            Categorie = "Mode",
                            Description = "Semelle amortissante haute densité pour un confort optimal au quotidien et en course.",
                            ImageUrl = "/images/products/chaussures.svg"
                        },
                        new Produit
                        {
                            Nom = "Service Thé Céramique",
                            Prix = 189.00m,
                            Stock = 25,
                            Categorie = "Maison & Cuisine",
                            Description = "Théière artisanale accompagnée de 4 tasses assorties en céramique émaillée.",
                            ImageUrl = "/images/products/theiere.svg"
                        },
                        new Produit
                        {
                            Nom = "Lampe Bureau LED Tactile",
                            Prix = 159.00m,
                            Stock = 16,
                            Categorie = "Maison & Cuisine",
                            Description = "3 niveaux de luminosité, bras articulé et mode protection des yeux.",
                            ImageUrl = "/images/products/lampe.svg"
                        },
                        new Produit
                        {
                            Nom = "Sac à Dos Laptop 15\"",
                            Prix = 229.00m,
                            Stock = 20,
                            Categorie = "Accessoires",
                            Description = "Tissu imperméable, compartiment matelassé pour PC 15,6 pouces et port USB externe.",
                            ImageUrl = "/images/products/sac.svg"
                        }
                    );
                    await context.SaveChangesAsync();
                }

                if (!await context.Clients.AnyAsync())
                {
                    var passwordHasher = provider.GetRequiredService<IPasswordHasher>();
                    context.Clients.Add(new Client
                    {
                        NomComplet = "Amina El Amrani",
                        Email = "client@shop.ma",
                        MotDePasseHash = passwordHasher.Hasher("Client123!"),
                        AdresseLivraison = "Boulevard Zerktouni, Casablanca, Maroc",
                        Telephone = "0612345678",
                        DateCreation = DateTime.UtcNow
                    });
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Initialisation SQL Server ignorée (base indisponible ou non démarrée).");
            }
        }
    }
}
