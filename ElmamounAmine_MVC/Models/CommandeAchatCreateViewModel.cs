
using System.ComponentModel.DataAnnotations;

namespace ElmamounAmine_MVC.Models
{
    public class CommandeAchatCreateViewModel
    {
        [Required(ErrorMessage = "Veuillez choisir un fournisseur.")]
        public int FournisseurId { get; set; }

        public List<LigneCommandeViewModel> Lignes { get; set; }
            = new List<LigneCommandeViewModel>
            {
                new LigneCommandeViewModel()
            };
    }

    public class LigneCommandeViewModel
    {
        [Required]
        public int ProduitId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "La quantité doit être supérieure à 0.")]
        public int Quantite { get; set; } = 1;

        [Range(0.01, 999999999,
            ErrorMessage = "Le prix doit être supérieur à 0.")]
        public decimal PrixUnitaireAchat { get; set; }
    }
}
