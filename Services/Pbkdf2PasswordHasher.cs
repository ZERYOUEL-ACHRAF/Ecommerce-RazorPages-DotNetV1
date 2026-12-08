using System.Security.Cryptography;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services
{
    /// <summary>
    /// Hachage sécurisé PBKDF2-SHA256 avec sel aléatoire.
    /// Larman (Pure Fabrication) + SOLID (SRP).
    /// </summary>
    public class Pbkdf2PasswordHasher : IPasswordHasher
    {
        private const int TailleSel = 16;
        private const int TailleCle = 32;
        private const int Iterations = 100_000;

        public string Hasher(string motDePasse)
        {
            if (string.IsNullOrEmpty(motDePasse))
            {
                throw new ArgumentException("Le mot de passe ne peut pas être vide.", nameof(motDePasse));
            }

            var sel = RandomNumberGenerator.GetBytes(TailleSel);
            using var pbkdf2 = new Rfc2898DeriveBytes(motDePasse, sel, Iterations, HashAlgorithmName.SHA256);
            var cle = pbkdf2.GetBytes(TailleCle);

            return $"{Iterations}.{Convert.ToBase64String(sel)}.{Convert.ToBase64String(cle)}";
        }

        public bool Verifier(string motDePasse, string hashStocke)
        {
            if (string.IsNullOrEmpty(motDePasse) || string.IsNullOrWhiteSpace(hashStocke))
            {
                return false;
            }

            var parties = hashStocke.Split('.', 3);
            if (parties.Length != 3 || !int.TryParse(parties[0], out var iterations))
            {
                return false;
            }

            try
            {
                var sel = Convert.FromBase64String(parties[1]);
                var cleAttendue = Convert.FromBase64String(parties[2]);

                using var pbkdf2 = new Rfc2898DeriveBytes(motDePasse, sel, iterations, HashAlgorithmName.SHA256);
                var cleCalculee = pbkdf2.GetBytes(cleAttendue.Length);

                return CryptographicOperations.FixedTimeEquals(cleCalculee, cleAttendue);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
