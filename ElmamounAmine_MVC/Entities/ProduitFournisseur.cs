using System.ComponentModel.DataAnnotations.Schema;

namespace ElmamounAmine_MVC.Entities
{
    public class ProduitFournisseur
    {
        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        public int FournisseurId { get; set; }
        public Fournisseur? Fournisseur { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixAchatFournisseur { get; set; }

        public int DelaiLivraisonJours { get; set; } = 3;
    }
}