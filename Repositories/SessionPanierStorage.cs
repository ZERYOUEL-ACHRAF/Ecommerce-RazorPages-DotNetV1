using System.Text.Json;
using Microsoft.AspNetCore.Http;
using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;

namespace WebApplication1.Repositories
{
    /// <summary>
    /// Stockage du panier dans la session HTTP ASP.NET Core.
    /// Larman (Pure Fabrication &amp; Protected Variations) : découple PanierService du mécanisme de session.
    /// </summary>
    public class SessionPanierStorage : IPanierStorage
    {
        private const string CleSessionPanier = "ECOMMERCE_PANIER_V1";
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionPanierStorage(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Panier Charger()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null)
            {
                return new Panier();
            }

            var json = session.GetString(CleSessionPanier);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new Panier();
            }

            return JsonSerializer.Deserialize<Panier>(json, JsonOptions) ?? new Panier();
        }

        public void Sauvegarder(Panier panier)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return;

            var json = JsonSerializer.Serialize(panier, JsonOptions);
            session.SetString(CleSessionPanier, json);
        }

        public void Supprimer()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            session?.Remove(CleSessionPanier);
        }
    }
}
