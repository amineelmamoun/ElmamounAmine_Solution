using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElmamounAmine_MVC.Entities
{
    public class CommandeAchat
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string NumeroCommande { get; set; } = string.Empty;

        public DateTime DateCommande { get; set; } = DateTime.Now;

        public StatutCommande Statut { get; set; } = StatutCommande.EnAttente;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantTotal { get; set; }

        public int FournisseurId { get; set; }
        public Fournisseur? Fournisseur { get; set; }

        public ICollection<LigneCommande> LignesCommande { get; set; } = new List<LigneCommande>();
    }
}