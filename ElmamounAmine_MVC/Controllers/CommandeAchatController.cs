
using ElmamounAmine_MVC.Data;
using ElmamounAmine_MVC.Entities;
using ElmamounAmine_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ElmamounAmine_MVC.Controllers
{
    [Authorize]
    public class CommandeAchatController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommandeAchatController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CommandeAchat
        public async Task<IActionResult> Index()
        {
            var commandes = await _context.CommandesAchat
                .AsNoTracking()
                .Include(c => c.Fournisseur)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();

            return View(commandes);
        }

        // GET: CommandeAchat/Details/1
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var commande = await _context.CommandesAchat
                .AsNoTracking()
                .Include(c => c.Fournisseur)
                .Include(c => c.LignesCommande)
                    .ThenInclude(l => l.Produit)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (commande == null)
                return NotFound();

            return View(commande);
        }

        // GET: CommandeAchat/Create
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await ChargerFournisseurs();
            await ChargerProduits();

            return View(new CommandeAchatCreateViewModel());
        }

        // POST: CommandeAchat/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            CommandeAchatCreateViewModel model)
        {
            var fournisseur = await _context.Fournisseurs
                .FirstOrDefaultAsync(f => f.Id == model.FournisseurId);

            if (fournisseur == null)
            {
                ModelState.AddModelError(
                    "FournisseurId",
                    "Fournisseur introuvable.");
            }

            if (model.Lignes == null || !model.Lignes.Any())
            {
                ModelState.AddModelError(
                    "",
                    "Ajoutez au moins un produit.");
            }

            if (model.Lignes != null)
            {
                foreach (var ligne in model.Lignes)
                {
                    if (ligne.Quantite <= 0)
                    {
                        ModelState.AddModelError(
                            "",
                            "La quantité doit être supérieure à zéro.");
                        continue;
                    }

                    if (ligne.PrixUnitaireAchat <= 0)
                    {
                        ModelState.AddModelError(
                            "",
                            "Le prix d'achat doit être supérieur à zéro.");
                        continue;
                    }

                    var produit = await _context.Produits
                        .FirstOrDefaultAsync(p => p.Id == ligne.ProduitId);

                    if (produit == null)
                    {
                        ModelState.AddModelError(
                            "",
                            "Un produit sélectionné est introuvable.");

                        continue;
                    }

                    bool fournisseurAssocie =
                        await _context.ProduitFournisseurs.AnyAsync(pf =>
                            pf.ProduitId == ligne.ProduitId &&
                            pf.FournisseurId == model.FournisseurId);

                    if (!fournisseurAssocie)
                    {
                        ModelState.AddModelError(
                            "",
                            $"Le produit {produit.Nom} n'est pas associé à ce fournisseur.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                await ChargerFournisseurs(model.FournisseurId);
                await ChargerProduits();

                return View(model);
            }

            // Les lignes ont été validées avant cette étape.
            var lignes = model.Lignes!;

            var commande = new CommandeAchat
            {
                NumeroCommande = "ACH-" +
                    Guid.NewGuid().ToString("N")[..12].ToUpper(),

                DateCommande = DateTime.Now,
                Statut = StatutCommande.EnAttente,
                FournisseurId = model.FournisseurId,

                MontantTotal = lignes.Sum(
                    l => l.Quantite * l.PrixUnitaireAchat)
            };

            foreach (var ligne in lignes)
            {
                commande.LignesCommande.Add(new LigneCommande
                {
                    ProduitId = ligne.ProduitId,
                    Quantite = ligne.Quantite,
                    PrixUnitaireAchat = ligne.PrixUnitaireAchat
                });
            }

            _context.CommandesAchat.Add(commande);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Commande créée avec succès.";

            return RedirectToAction(nameof(Index));
        }

        // POST: CommandeAchat/Valider
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Valider(int id)
        {
            var commande = await _context.CommandesAchat
                .FirstOrDefaultAsync(c => c.Id == id);

            if (commande == null)
                return NotFound();

            if (commande.Statut != StatutCommande.EnAttente)
            {
                TempData["Error"] =
                    "Seule une commande en attente peut être validée.";

                return RedirectToAction(nameof(Details), new { id });
            }

            commande.Statut = StatutCommande.Validee;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Commande validée avec succès.";

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: CommandeAchat/Recevoir
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Recevoir(int id)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var commande = await _context.CommandesAchat
                    .Include(c => c.LignesCommande)
                    .ThenInclude(l => l.Produit)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (commande == null)
                {
                    await transaction.RollbackAsync();
                    return NotFound();
                }

                if (commande.Statut != StatutCommande.Validee)
                {
                    await transaction.RollbackAsync();

                    TempData["Error"] =
                        "Seule une commande validée peut être réceptionnée.";

                    return RedirectToAction(nameof(Details), new { id });
                }

                foreach (var ligne in commande.LignesCommande)
                {
                    if (ligne.Produit == null)
                    {
                        throw new Exception("Produit introuvable.");
                    }

                    if (ligne.Quantite <= 0)
                    {
                        throw new Exception("Quantité invalide.");
                    }

                    // Mise à jour du stock
                    ligne.Produit.QuantiteStock += ligne.Quantite;

                    // Enregistrement du mouvement d'entrée
                    var mouvement = new MouvementStock
                    {
                        ProduitId = ligne.ProduitId,
                        Type = TypeMouvement.Entree,
                        Quantite = ligne.Quantite,
                        DateMouvement = DateTime.Now,
                        Motif = "Réception commande " +
                                commande.NumeroCommande
                    };

                    _context.MouvementsStock.Add(mouvement);
                }

                // Changement du statut
                commande.Statut = StatutCommande.Livree;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["Success"] =
                    "Commande réceptionnée. Le stock a été mis à jour.";

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Erreur lors de la réception. Aucune modification n'a été enregistrée.";

                return RedirectToAction(nameof(Details), new { id });
            }
        }

        // Charger les fournisseurs
        private async Task ChargerFournisseurs(int? selectedId = null)
        {
            var fournisseurs = await _context.Fournisseurs
                .OrderBy(f => f.Nom)
                .ToListAsync();

            ViewBag.FournisseurId = new SelectList(
                fournisseurs,
                "Id",
                "Nom",
                selectedId);
        }

        // Charger les produits
        private async Task ChargerProduits()
        {
            var produits = await _context.Produits
                .OrderBy(p => p.Nom)
                .ToListAsync();

            ViewBag.Produits = new SelectList(
                produits,
                "Id",
                "Nom");
        }
    }
}
