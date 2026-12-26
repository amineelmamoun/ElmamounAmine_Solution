
using ElmamounAmine_MVC.Data;
using ElmamounAmine_MVC.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ElmamounAmine_MVC.Controllers
{
    [Authorize]
    public class ProduitsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProduitsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Produits
        // Admin et User peuvent consulter les produits
        public async Task<IActionResult> Index()
        {
            var produits = await _context.Produits
                .Include(p => p.Categorie)
                .AsNoTracking()
                .OrderBy(p => p.Nom)
                .ToListAsync();

            return View(produits);
        }

        // GET: Produits/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var produit = await _context.Produits
                .Include(p => p.Categorie)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (produit == null)
                return NotFound();

            return View(produit);
        }

        // GET: Produits/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ChargerCategoriesDropDown();
            return View();
        }

        // POST: Produits/Create
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Reference,Nom,Description,PrixUnitaire,QuantiteStock,SeuilAlerte,CategorieId")]
            Produit produit)
        {
            bool referenceExiste = await _context.Produits
                .AnyAsync(p => p.Reference == produit.Reference);

            if (referenceExiste)
            {
                ModelState.AddModelError(
                    nameof(Produit.Reference),
                    "Cette référence produit existe déjà.");
            }

            if (ModelState.IsValid)
            {
                produit.DateCreation = DateTime.Now;

                _context.Produits.Add(produit);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Produit ajouté avec succès.";

                return RedirectToAction(nameof(Index));
            }

            ChargerCategoriesDropDown(produit.CategorieId);
            return View(produit);
        }

        // GET: Produits/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var produit = await _context.Produits.FindAsync(id);

            if (produit == null)
                return NotFound();

            ChargerCategoriesDropDown(produit.CategorieId);
            return View(produit);
        }

        // POST: Produits/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Reference,Nom,Description,PrixUnitaire,QuantiteStock,SeuilAlerte,CategorieId")]
            Produit produitModifie)
        {
            if (id != produitModifie.Id)
                return NotFound();

            bool referenceExiste = await _context.Produits
                .AnyAsync(p =>
                    p.Reference == produitModifie.Reference &&
                    p.Id != id);

            if (referenceExiste)
            {
                ModelState.AddModelError(
                    nameof(Produit.Reference),
                    "Cette référence est déjà utilisée par un autre produit.");
            }

            if (ModelState.IsValid)
            {
                var produit = await _context.Produits.FindAsync(id);

                if (produit == null)
                    return NotFound();

                produit.Reference = produitModifie.Reference;
                produit.Nom = produitModifie.Nom;
                produit.Description = produitModifie.Description;
                produit.PrixUnitaire = produitModifie.PrixUnitaire;
                produit.QuantiteStock = produitModifie.QuantiteStock;
                produit.SeuilAlerte = produitModifie.SeuilAlerte;
                produit.CategorieId = produitModifie.CategorieId;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Produit modifié avec succès.";

                return RedirectToAction(nameof(Index));
            }

            ChargerCategoriesDropDown(produitModifie.CategorieId);
            return View(produitModifie);
        }

        // GET: Produits/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var produit = await _context.Produits
                .Include(p => p.Categorie)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (produit == null)
                return NotFound();

            return View(produit);
        }

        // POST: Produits/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var produit = await _context.Produits.FindAsync(id);

            if (produit == null)
                return NotFound();

            // Vérifier les relations avant suppression
            bool aDesMouvements = await _context.MouvementsStock
                .AnyAsync(m => m.ProduitId == id);

            bool aDesFournisseurs = await _context.ProduitFournisseurs
                .AnyAsync(pf => pf.ProduitId == id);

            bool aDesCommandes = await _context.LignesCommande
                .AnyAsync(l => l.ProduitId == id);

            if (aDesMouvements || aDesFournisseurs || aDesCommandes)
            {
                TempData["Error"] =
                    "Impossible de supprimer ce produit car il est lié à des mouvements, fournisseurs ou commandes.";

                return RedirectToAction(nameof(Index));
            }

            _context.Produits.Remove(produit);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Produit supprimé avec succès.";

            return RedirectToAction(nameof(Index));
        }

        // Charger les catégories dans le formulaire
        private void ChargerCategoriesDropDown(object? selectedCategorie = null)
        {
            var categories = _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Nom)
                .ToList();

            ViewData["CategorieId"] = new SelectList(
                categories,
                "Id",
                "Nom",
                selectedCategorie);
        }
    }
}
