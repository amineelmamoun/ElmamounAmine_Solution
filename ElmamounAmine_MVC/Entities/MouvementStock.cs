using System.ComponentModel.DataAnnotations;

namespace ElmamounAmine_MVC.Entities
{
    public class MouvementStock
    {
        public int Id { get; set; }

        public TypeMouvement Type { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantite { get; set; }

        public DateTime DateMouvement { get; set; } = DateTime.Now;

        [StringLength(250)]
        public string? Motif { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }
    }
}