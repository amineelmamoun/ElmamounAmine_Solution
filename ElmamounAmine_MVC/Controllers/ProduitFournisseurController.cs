
using ElmamounAmine_MVC.Data;
using ElmamounAmine_MVC.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ElmamounAmine_MVC.Controllers
{
    [Authorize]
    public class ProduitFournisseurController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProduitFournisseurController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Liste des associations
        public async Task<IActionResult> Index()
        {
            var associations = await _context.ProduitFournisseurs
                .Include(pf => pf.Produit)
                .Include(pf => pf.Fournisseur)
                .ToListAsync();

            return View(associations);
        }

        // Formulaire d'ajout
        public async Task<IActionResult> Create()
        {
            await ChargerListes();
            return View();
        }

        // Enregistrer une association
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ProduitId,FournisseurId,PrixAchatFournisseur,DelaiLivraisonJours")]
            ProduitFournisseur association)
        {
            bool existe = await _context.ProduitFournisseurs
                .AnyAsync(pf =>
                    pf.ProduitId == association.ProduitId &&
                    pf.FournisseurId == association.FournisseurId);

            if (existe)
            {
                ModelState.AddModelError(
                    "ProduitId",
                    "Cette association existe déjà.");
            }

            if (ModelState.IsValid)
            {
                _context.ProduitFournisseurs.Add(association);
                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Association ajoutée avec succès.";

                return RedirectToAction(nameof(Index));
            }

            await ChargerListes(
                association.ProduitId,
                association.FournisseurId);

            return View(association);
        }

        // Supprimer une association
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(
            int produitId, int fournisseurId)
        {
            var association = await _context.ProduitFournisseurs
                .FindAsync(produitId, fournisseurId);

            if (association == null)
                return NotFound();

            _context.ProduitFournisseurs.Remove(association);
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Association supprimée avec succès.";

            return RedirectToAction(nameof(Index));
        }

        // Charger les listes déroulantes
        private async Task ChargerListes(
            int? produitId = null,
            int? fournisseurId = null)
        {
            var produits = await _context.Produits
                .OrderBy(p => p.Nom)
                .ToListAsync();

            var fournisseurs = await _context.Fournisseurs
                .OrderBy(f => f.Nom)
                .ToListAsync();

            ViewData["ProduitId"] =
                new SelectList(produits, "Id", "Nom", produitId);

            ViewData["FournisseurId"] =
                new SelectList(fournisseurs, "Id", "Nom", fournisseurId);
        }
    }
}
