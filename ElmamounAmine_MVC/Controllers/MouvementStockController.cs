using ElmamounAmine_MVC.Data;
using ElmamounAmine_MVC.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ElmamounAmine_MVC.Controllers
{
    [Authorize]
    public class MouvementStockController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MouvementStockController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MouvementStock
        public async Task<IActionResult> Index()
        {
            var mouvements = await _context.MouvementsStock
                .Include(m => m.Produit)
                .OrderByDescending(m => m.DateMouvement)
                .ToListAsync();

            return View(mouvements);
        }

        // GET: MouvementStock/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var mouvement = await _context.MouvementsStock
                .Include(m => m.Produit)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mouvement == null)
                return NotFound();

            return View(mouvement);
        }

        // GET: MouvementStock/Create
        public async Task<IActionResult> Create()
        {
            await ChargerProduits();
            return View();
        }

        // POST: MouvementStock/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Type,Quantite,Motif,ProduitId")] MouvementStock mouvement)
        {
            var produit = await _context.Produits
                .FirstOrDefaultAsync(p => p.Id == mouvement.ProduitId);

            if (produit == null)
            {
                ModelState.AddModelError("ProduitId", "Produit introuvable.");
            }

            if (!Enum.IsDefined(typeof(TypeMouvement), mouvement.Type))
            {
                ModelState.AddModelError("Type", "Type de mouvement invalide.");
            }

            if (ModelState.IsValid && produit != null)
            {
                if (mouvement.Type == TypeMouvement.Sortie &&
                    mouvement.Quantite > produit.QuantiteStock)
                {
                    ModelState.AddModelError(
                        "Quantite",
                        "Stock insuffisant pour effectuer cette sortie.");
                }
                else
                {
                    if (mouvement.Type == TypeMouvement.Entree)
                    {
                        produit.QuantiteStock += mouvement.Quantite;
                    }
                    else if (mouvement.Type == TypeMouvement.Sortie)
                    {
                        produit.QuantiteStock -= mouvement.Quantite;
                    }
                    else if (mouvement.Type == TypeMouvement.Ajustement)
                    {
                        produit.QuantiteStock = mouvement.Quantite;
                    }

                    mouvement.DateMouvement = DateTime.Now;

                    _context.MouvementsStock.Add(mouvement);

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Mouvement enregistré avec succès.";

                    return RedirectToAction(nameof(Index));
                }
            }

            await ChargerProduits(mouvement.ProduitId);
            return View(mouvement);
        }

        // GET: MouvementStock/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var mouvement = await _context.MouvementsStock
                .Include(m => m.Produit)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mouvement == null)
                return NotFound();

            return View(mouvement);
        }

        // POST: MouvementStock/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mouvement = await _context.MouvementsStock
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mouvement == null)
                return NotFound();

            TempData["Error"] =
                "Suppression désactivée : une opération de stock doit être annulée par un mouvement inverse.";

            return RedirectToAction(nameof(Index));
        }

        private async Task ChargerProduits(int? produitId = null)
        {
            var produits = await _context.Produits
                .OrderBy(p => p.Nom)
                .ToListAsync();

            ViewData["ProduitId"] = new SelectList(
                produits,
                "Id",
                "Nom",
                produitId);
        }
    }
}
