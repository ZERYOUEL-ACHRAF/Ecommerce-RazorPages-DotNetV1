using WebApplication1.Models;

namespace WebApplication1.Repositories.Interfaces
{
    /// <summary>
    /// Abstraction de persistance du Panier.
    /// Larman (Protected Variations) : permet de remplacer le stockage Session par BDD ou Cookie sans impacter les services.
    /// </summary>
    public interface IPanierStorage
    {
        Panier Charger();
        void Sauvegarder(Panier panier);
        void Supprimer();
    }
}
