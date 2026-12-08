using Microsoft.AspNetCore.Http;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services
{
    /// <summary>
    /// Stockage de l'identifiant du client connecté dans la session HTTP.
    /// Larman (Protected Variations) + SOLID (SRP).
    /// </summary>
    public class ClientSessionService : IClientSessionService
    {
        private const string CleClientId = "ECOMMERCE_CLIENT_ID";
        private const string CleClientPrenom = "ECOMMERCE_CLIENT_PRENOM";

        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClientSessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? ObtenirClientId()
        {
            return _httpContextAccessor.HttpContext?.Session?.GetInt32(CleClientId);
        }

        public string? ObtenirClientPrenom()
        {
            return _httpContextAccessor.HttpContext?.Session?.GetString(CleClientPrenom);
        }

        public void DefinirClientConnecte(int clientId, string prenom)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return;

            session.SetInt32(CleClientId, clientId);
            session.SetString(CleClientPrenom, prenom);
        }

        public void EffacerSessionClient()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return;

            session.Remove(CleClientId);
            session.Remove(CleClientPrenom);
        }
    }
}
