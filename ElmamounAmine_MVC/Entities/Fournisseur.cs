using System.ComponentModel.DataAnnotations;

namespace ElmamounAmine_MVC.Entities
{
    public class Fournisseur
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Nom { get; set; } = string.Empty;

        [Required, EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(30)]
        public string? Telephone { get; set; }

        [StringLength(250)]
        public string? Adresse { get; set; }

        public ICollection<ProduitFournisseur> ProduitFournisseurs { get; set; } = new List<ProduitFournisseur>();
        public ICollection<CommandeAchat> CommandesAchat { get; set; } = new List<CommandeAchat>();
    }
}