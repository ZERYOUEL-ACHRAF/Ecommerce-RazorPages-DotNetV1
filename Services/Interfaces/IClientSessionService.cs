namespace WebApplication1.Services.Interfaces
{
    /// <summary>
    /// Abstraction de gestion de l'état de session du client connecté.
    /// Larman (Protected Variations) + SOLID (SRP, DIP).
    /// </summary>
    public interface IClientSessionService
    {
        int? ObtenirClientId();
        string? ObtenirClientPrenom();
        void DefinirClientConnecte(int clientId, string prenom);
        void EffacerSessionClient();
    }
}
