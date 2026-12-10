using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElmamounAmine_MVC.Entities
{
    public class LigneCommande
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantite { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaireAchat { get; set; }

        public int CommandeAchatId { get; set; }
        public CommandeAchat? CommandeAchat { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }
    }
}