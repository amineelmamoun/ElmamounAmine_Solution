
using ElmamounAmine_MVC.Data;
using ElmamounAmine_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ElmamounAmine_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Statistiques générales
            ViewBag.TotalProduits = await _context.Produits.CountAsync();

            ViewBag.TotalFournisseurs = await _context.Fournisseurs.CountAsync();

            ViewBag.TotalMouvements = await _context.MouvementsStock.CountAsync();

            ViewBag.ProduitsEnAlerte = await _context.Produits
                .CountAsync(p => p.QuantiteStock <= p.SeuilAlerte);

            ViewBag.ValeurStock = await _context.Produits
                .SumAsync(p => p.PrixUnitaire * p.QuantiteStock);

            // Derniers 5 mouvements de stock
            ViewBag.DerniersMouvements = await _context.MouvementsStock
                .Include(m => m.Produit)
                .OrderByDescending(m => m.DateMouvement)
                .Take(5)
                .ToListAsync();

            // Produits en alerte
            ViewBag.ListeProduitsEnAlerte = await _context.Produits
                .Include(p => p.Categorie)
                .Where(p => p.QuantiteStock <= p.SeuilAlerte)
                .OrderBy(p => p.QuantiteStock)
                .ToListAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
