using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services
{
    /// <summary>
    /// Contrôleur applicatif Client (inscription, authentification, session, profil).
    /// SOLID (SRP, DIP) + Larman (Controller / Pure Fabrication).
    /// </summary>
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IClientSessionService _clientSessionService;

        public ClientService(
            IClientRepository clientRepository,
            IPasswordHasher passwordHasher,
            IClientSessionService clientSessionService)
        {
            _clientRepository = clientRepository;
            _passwordHasher = passwordHasher;
            _clientSessionService = clientSessionService;
        }

        public async Task<ResultatOperation<Client>> InscrireAsync(
            string nomComplet,
            string email,
            string motDePasse,
            string adresseLivraison,
            string? telephone)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(motDePasse))
            {
                return ResultatOperation<Client>.Echec("L'e-mail et le mot de passe sont obligatoires.");
            }

            if (motDePasse.Length < 6)
            {
                return ResultatOperation<Client>.Echec("Le mot de passe doit contenir au moins 6 caractères.");
            }

            if (await _clientRepository.EmailExisteAsync(email))
            {
                return ResultatOperation<Client>.Echec("Un compte client existe déjà avec cette adresse e-mail.");
            }

            var client = new Client
            {
                NomComplet = nomComplet.Trim(),
                Email = email.Trim().ToLowerInvariant(),
                MotDePasseHash = _passwordHasher.Hasher(motDePasse),
                AdresseLivraison = adresseLivraison.Trim(),
                Telephone = string.IsNullOrWhiteSpace(telephone) ? null : telephone.Trim(),
                DateCreation = DateTime.UtcNow
            };

            await _clientRepository.AjouterAsync(client);
            _clientSessionService.DefinirClientConnecte(client.Id, client.ObtenirPrenom());

            return ResultatOperation<Client>.Ok(client, "Votre compte client a été créé avec succès.");
        }

        public async Task<ResultatOperation<Client>> AuthentifierAsync(string email, string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(motDePasse))
            {
                return ResultatOperation<Client>.Echec("Veuillez saisir votre e-mail et votre mot de passe.");
            }

            var client = await _clientRepository.ObtenirParEmailAsync(email);
            if (client == null || !_passwordHasher.Verifier(motDePasse, client.MotDePasseHash))
            {
                return ResultatOperation<Client>.Echec("E-mail ou mot de passe incorrect.");
            }

            _clientSessionService.DefinirClientConnecte(client.Id, client.ObtenirPrenom());
            return ResultatOperation<Client>.Ok(client, $"Bienvenue {client.ObtenirPrenom()} !");
        }

        public void Deconnecter()
        {
            _clientSessionService.EffacerSessionClient();
        }

        public int? ObtenirClientConnecteId()
        {
            return _clientSessionService.ObtenirClientId();
        }

        public string? ObtenirPrenomClientConnecte()
        {
            return _clientSessionService.ObtenirClientPrenom();
        }

        public async Task<Client?> ObtenirClientConnecteAsync()
        {
            var clientId = _clientSessionService.ObtenirClientId();
            if (!clientId.HasValue)
            {
                return null;
            }

            var client = await _clientRepository.ObtenirParIdAsync(clientId.Value);
            if (client == null)
            {
                _clientSessionService.EffacerSessionClient();
                return null;
            }

            return client;
        }

        public async Task<ResultatOperation<Client>> MettreAJourProfilAsync(
            int clientId,
            string nomComplet,
            string adresseLivraison,
            string? telephone)
        {
            var client = await _clientRepository.ObtenirParIdAsync(clientId);
            if (client == null)
            {
                return ResultatOperation<Client>.Echec("Client introuvable.");
            }

            client.NomComplet = nomComplet.Trim();
            client.AdresseLivraison = adresseLivraison.Trim();
            client.Telephone = string.IsNullOrWhiteSpace(telephone) ? null : telephone.Trim();

            await _clientRepository.MettreAJourAsync(client);
            _clientSessionService.DefinirClientConnecte(client.Id, client.ObtenirPrenom());

            return ResultatOperation<Client>.Ok(client, "Votre profil a été mis à jour.");
        }
    }
}
