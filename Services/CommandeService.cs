using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services
{
    /// <summary>
    /// Orchestration de la validation de commande et du suivi.
    /// Larman (Controller / Creator delegation) + SOLID (SRP, OCP via ICalculateurFraisLivraison, DIP).
    /// </summary>
    public class CommandeService : ICommandeService
    {
        private readonly ICommandeRepository _commandeRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IProduitRepository _produitRepository;
        private readonly IPanierService _panierService;
        private readonly ICalculateurFraisLivraison _calculateurLivraison;
        private readonly IUnitOfWork _unitOfWork;

        public CommandeService(
            ICommandeRepository commandeRepository,
            IClientRepository clientRepository,
            IProduitRepository produitRepository,
            IPanierService panierService,
            ICalculateurFraisLivraison calculateurLivraison,
            IUnitOfWork unitOfWork)
        {
            _commandeRepository = commandeRepository;
            _clientRepository = clientRepository;
            _produitRepository = produitRepository;
            _panierService = panierService;
            _calculateurLivraison = calculateurLivraison;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> EstPremiereCommandeClientAsync(int? clientId)
        {
            if (!clientId.HasValue)
            {
                return true;
            }

            return !await _commandeRepository.ClientADejaCommandeAsync(clientId.Value);
        }

        public async Task<ResultatOperation<Commande>> PasserCommandeAsync(int clientId, string adresseLivraison)
        {
            if (string.IsNullOrWhiteSpace(adresseLivraison))
            {
                return ResultatOperation<Commande>.Echec("L'adresse de livraison est obligatoire.");
            }

            var client = await _clientRepository.ObtenirParIdAsync(clientId);
            if (client == null)
            {
                return ResultatOperation<Commande>.Echec("Compte client introuvable. Veuillez vous reconnecter.");
            }

            var panier = _panierService.ObtenirPanier();
            if (panier.EstVide)
            {
                return ResultatOperation<Commande>.Echec("Votre panier est vide.");
            }

            var estPremiereCommande = !await _commandeRepository.ClientADejaCommandeAsync(clientId);

            var commande = new Commande
            {
                NumeroCommande = $"CMD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                ClientId = client.Id,
                DateCommande = DateTime.UtcNow,
                AdresseLivraison = adresseLivraison.Trim(),
                Statut = StatutCommande.Confirmee
            };

            try
            {
                await _unitOfWork.ExecuterDansTransactionAsync(async () =>
                {
                    var panierVerifie = new Panier();

                    foreach (var ligne in panier.Lignes)
                    {
                        var produit = await _produitRepository.ObtenirParIdAsync(ligne.ProduitId);
                        if (produit == null)
                        {
                            throw new InvalidOperationException($"Le produit '{ligne.NomProduit}' n'est plus disponible.");
                        }

                        // Larman Information Expert : le produit contrôle et décrémente son propre stock.
                        produit.RetirerDuStock(ligne.Quantite);
                        await _produitRepository.MettreAJourAsync(produit);

                        // Larman Creator : la commande instancie ses lignes avec le prix actuel vérifié.
                        commande.AjouterLigne(produit, ligne.Quantite);
                        panierVerifie.Lignes.Add(new LignePanier
                        {
                            ProduitId = produit.Id,
                            NomProduit = produit.Nom,
                            PrixUnitaire = produit.Prix,
                            Quantite = ligne.Quantite,
                            StockDisponible = produit.Stock
                        });
                    }

                    var fraisLivraison = _calculateurLivraison.CalculerFrais(panierVerifie, estPremiereCommande);
                    commande.DefinirFraisLivraison(fraisLivraison);
                    await _commandeRepository.AjouterAsync(commande);
                });
            }
            catch (InvalidOperationException ex)
            {
                return ResultatOperation<Commande>.Echec(ex.Message);
            }

            _panierService.ViderPanier();
            return ResultatOperation<Commande>.Ok(commande, $"Commande {commande.NumeroCommande} confirmée avec succès !");
        }

        public Task<IList<Commande>> ObtenirCommandesClientAsync(int clientId)
        {
            return _commandeRepository.ObtenirParClientAsync(clientId);
        }

        public async Task<Commande?> ObtenirDetailsCommandeAsync(int commandeId, int? clientIdFiltre = null)
        {
            var commande = await _commandeRepository.ObtenirParIdAvecDetailsAsync(commandeId);
            if (commande == null)
            {
                return null;
            }

            if (clientIdFiltre.HasValue && commande.ClientId != clientIdFiltre.Value)
            {
                return null;
            }

            return commande;
        }

        public Task<IList<Commande>> ObtenirToutesCommandesAsync()
        {
            return _commandeRepository.ObtenirToutesAsync();
        }

        public async Task<ResultatOperation> ChangerStatutAsync(int commandeId, StatutCommande nouveauStatut)
        {
            var commande = await _commandeRepository.ObtenirParIdAvecDetailsAsync(commandeId);
            if (commande == null)
            {
                return ResultatOperation.Echec("Commande introuvable.");
            }

            commande.ChangerStatut(nouveauStatut);
            await _commandeRepository.MettreAJourAsync(commande);
            return ResultatOperation.Ok($"Statut de la commande {commande.NumeroCommande} mis à jour : {nouveauStatut}.");
        }
    }
}
