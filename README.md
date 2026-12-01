# Gestion de Catalogue E-Commerce — ASP.NET Core Razor Pages

* **Filière :** 2e année ILISI — FSTM
* **Module :** Technologies .NET
* **Encadrant :** Pr. El Bouziri
* **Réalisé par :** ZERYOUEL Achraf
* **Dépôt GitHub :** https://github.com/ZERYOUEL-ACHRAF/Ecommerce-RazorPages-DotNetV1

## Architecture du projet
Application web développée en **ASP.NET Core 6.0 (Razor Pages sans contrôleur)** avec **Entity Framework Core 6.0.36** (approche *Code-First* vers SQL Server) et une interface en **HTML5 / CSS3 pur** (sans JavaScript).

### Fichiers présents dans ce dépôt (aperçu de l'architecture)
* `Models/Produit.cs` : Entité métier et contraintes de validation (`[Required]`, `[StringLength(30)]`, `[Range]`).
* `Data/ApplicationDbContext.cs` : Contexte de base de données EF Core (`DbSet<Produit>`).
* `Migrations/` : Historique complet des migrations générées (`InitialCreate`, `AjoutContraintesProduit`, `ModelSnapshot`).
* `WebApplication1.csproj` : Configuration cible `net6.0` et références des packages NuGet.

### Prérequis pour exécuter le projet localement
Par mesure de confidentialité académique, les fichiers d'exécution et d'interface (`Program.cs`, `appsettings.json` et le dossier `Pages/Produits/`) ne sont pas inclus dans ce dépôt public. Pour exécuter l'application :
1. Ajouter `appsettings.json` avec la chaîne de connexion `DefaultConnection` vers `(localdb)\mssqllocaldb` (`Database=EcommerceDB`).
2. Ajouter `Program.cs` configurant `AddRazorPages()`, `AddDbContext<ApplicationDbContext>()` et `MapRazorPages()`.
3. Ajouter les vues Razor Pages (`Index`, `Create`, `Edit`, `Details`, `Delete`) dans `Pages/Produits/` puis lancer `Update-Database`.