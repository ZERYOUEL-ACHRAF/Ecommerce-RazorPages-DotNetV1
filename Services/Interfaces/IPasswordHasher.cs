namespace WebApplication1.Services.Interfaces
{
    /// <summary>
    /// Service de hachage et vérification sécurisée des mots de passe.
    /// SOLID (SRP, DIP) + Larman (Pure Fabrication).
    /// </summary>
    public interface IPasswordHasher
    {
        string Hasher(string motDePasse);
        bool Verifier(string motDePasse, string hashStocke);
    }
}
