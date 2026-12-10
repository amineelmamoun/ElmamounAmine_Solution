using ElmamounAmine_MVC.Data;
using ElmamounAmine_MVC.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ElmamounAmine_MVC.Controllers
{
    public class ProduitsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProduitsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Produits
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
            {
                return NotFound();
            }

            var produit = await _context.Produits
                .Include(p => p.Categorie)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (produit == null)
            {
                return NotFound();
            }

            return View(produit);
        }

        // GET: Produits/Create
        public IActionResult Create()
        {
            ChargerCategoriesDropDown();
            return View();
        }

        // POST: Produits/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Reference,Nom,Description,PrixUnitaire,QuantiteStock,SeuilAlerte,CategorieId")] Produit produit)
        {
            bool referenceExiste = await _context.Produits
                .AnyAsync(p => p.Reference == produit.Reference);

            if (referenceExiste)
            {
                ModelState.AddModelError(nameof(Produit.Reference), "Cette référence produit existe déjà.");
            }

            if (ModelState.IsValid)
            {
                produit.DateCreation = DateTime.Now;
                _context.Add(produit);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ChargerCategoriesDropDown(produit.CategorieId);
            return View(produit);
        }

        // GET: Produits/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
            {
                return NotFound();
            }

            ChargerCategoriesDropDown(produit.CategorieId);
            return View(produit);
        }

        // POST: Produits/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Reference,Nom,Description,PrixUnitaire,QuantiteStock,SeuilAlerte,DateCreation,CategorieId")] Produit produit)
        {
            if (id != produit.Id)
            {
                return NotFound();
            }

            bool referenceExiste = await _context.Produits
                .AnyAsync(p => p.Reference == produit.Reference && p.Id != produit.Id);

            if (referenceExiste)
            {
                ModelState.AddModelError(nameof(Produit.Reference), "Cette référence est déjà utilisée par un autre produit.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(produit);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProduitExists(produit.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ChargerCategoriesDropDown(produit.CategorieId);
            return View(produit);
        }

        // GET: Produits/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produit = await _context.Produits
                .Include(p => p.Categorie)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (produit == null)
            {
                return NotFound();
            }

            return View(produit);
        }

        // POST: Produits/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit != null)
            {
                _context.Produits.Remove(produit);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private void ChargerCategoriesDropDown(object? selectedCategorie = null)
        {
            var categories = _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Nom)
                .ToList();

            ViewData["CategorieId"] = new SelectList(categories, "Id", "Nom", selectedCategorie);
        }

        private bool ProduitExists(int id)
        {
            return _context.Produits.Any(e => e.Id == id);
        }
    }
}