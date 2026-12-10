using ElmamounAmine_MVC.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ElmamounAmine_MVC.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Produit> Produits { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<ProduitFournisseur> ProduitFournisseurs { get; set; }
        public DbSet<CommandeAchat> CommandesAchat { get; set; }
        public DbSet<LigneCommande> LignesCommande { get; set; }
        public DbSet<MouvementStock> MouvementsStock { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Clé primaire composée (N-N)
            builder.Entity<ProduitFournisseur>()
                .HasKey(pf => new { pf.ProduitId, pf.FournisseurId });

            builder.Entity<ProduitFournisseur>()
                .HasOne(pf => pf.Produit)
                .WithMany(p => p.ProduitFournisseurs)
                .HasForeignKey(pf => pf.ProduitId);

            builder.Entity<ProduitFournisseur>()
                .HasOne(pf => pf.Fournisseur)
                .WithMany(f => f.ProduitFournisseurs)
                .HasForeignKey(pf => pf.FournisseurId);

            // Référence produit unique
            builder.Entity<Produit>()
                .HasIndex(p => p.Reference)
                .IsUnique();

            // Empêcher la suppression d'une catégorie si elle a des produits
            builder.Entity<Produit>()
                .HasOne(p => p.Categorie)
                .WithMany(c => c.Produits)
                .HasForeignKey(p => p.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}