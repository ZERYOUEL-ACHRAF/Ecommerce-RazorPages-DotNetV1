namespace WebApplication1.Models
{
    /// <summary>
    /// Objet valeur regroupant les critères de filtrage du catalogue.
    /// </summary>
    public class ProduitCritereRecherche
    {
        public string? SearchNom { get; set; }
        public string? Categorie { get; set; }
        public decimal? PrixMax { get; set; }
        public string? EtatStock { get; set; }
        public bool UniquementEnStock { get; set; }
    }
}
