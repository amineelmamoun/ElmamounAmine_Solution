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
        public IActionResult Create()
        {
            return View();
        }

        // POST: Fournisseurs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Fournisseur fournisseur)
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
        public async Task<IActionResult> Edit(int id, Fournisseur fournisseur)
        {
            if (id != fournisseur.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(fournisseur);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(fournisseur);
        }

        // GET: Fournisseurs/Delete/1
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
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fournisseur = await _context.Fournisseurs.FindAsync(id);

            if (fournisseur != null)
            {
                _context.Fournisseurs.Remove(fournisseur);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}