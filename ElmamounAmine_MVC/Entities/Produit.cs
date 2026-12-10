using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElmamounAmine_MVC.Entities
{
    public class Produit
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Reference { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue)]
        public decimal PrixUnitaire { get; set; }

        [Range(0, int.MaxValue)]
        public int QuantiteStock { get; set; }

        [Range(0, int.MaxValue)]
        public int SeuilAlerte { get; set; } = 5;

        public DateTime DateCreation { get; set; } = DateTime.Now;

        public int CategorieId { get; set; }
        public Categorie? Categorie { get; set; }

        public ICollection<ProduitFournisseur> ProduitFournisseurs { get; set; } = new List<ProduitFournisseur>();
        public ICollection<MouvementStock> MouvementsStock { get; set; } = new List<MouvementStock>();
        public ICollection<LigneCommande> LignesCommande { get; set; } = new List<LigneCommande>();
    }
}