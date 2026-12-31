
using ElmamounAmine_MVC.Data;
using ElmamounAmine_MVC.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElmamounAmine_MVC.Controllers
{
    [Authorize]
    public class FournisseursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FournisseursController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Fournisseurs
        public async Task<IActionResult> Index()
        {
            var fournisseurs = await _context.Fournisseurs
                .AsNoTracking()
                .OrderBy(f => f.Nom)
                .ToListAsync();

            return View(fournisseurs);
        }

        // GET: Fournisseurs/Details/1
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var fournisseur = await _context.Fournisseurs
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);

            if (fournisseur == null)
                return NotFound();

            return View(fournisseur);
        }

        // GET: Fournisseurs/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Fournisseurs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [Bind("Nom,Email,Telephone,Adresse")] Fournisseur fournisseur)
        {
            if (ModelState.IsValid)
            {
                _context.Fournisseurs.Add(fournisseur);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(fournisseur);
        }

        // GET: Fournisseurs/Edit/1
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var fournisseur = await _context.Fournisseurs.FindAsync(id);

            if (fournisseur == null)
                return NotFound();

            return View(fournisseur);
        }

        // POST: Fournisseurs/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Nom,Email,Telephone,Adresse")] Fournisseur fournisseur)
        {
            if (id != fournisseur.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var fournisseurExistant =
                    await _context.Fournisseurs.FindAsync(id);

                if (fournisseurExistant == null)
                    return NotFound();

                fournisseurExistant.Nom = fournisseur.Nom;
                fournisseurExistant.Email = fournisseur.Email;
                fournisseurExistant.Telephone = fournisseur.Telephone;
                fournisseurExistant.Adresse = fournisseur.Adresse;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(fournisseur);
        }

        // GET: Fournisseurs/Delete/1
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var fournisseur = await _context.Fournisseurs
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);

            if (fournisseur == null)
                return NotFound();

            return View(fournisseur);
        }

        // POST: Fournisseurs/Delete/1
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fournisseur = await _context.Fournisseurs
                .Include(f => f.ProduitFournisseurs)
                .Include(f => f.CommandesAchat)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (fournisseur == null)
                return NotFound();

            if (fournisseur.ProduitFournisseurs.Any()
                || fournisseur.CommandesAchat.Any())
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Impossible de supprimer ce fournisseur car il est lié à des produits ou des commandes.");

                return View("Delete", fournisseur);
            }

            _context.Fournisseurs.Remove(fournisseur);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
