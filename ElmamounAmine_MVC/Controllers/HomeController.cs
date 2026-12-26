
using ElmamounAmine_MVC.Data;
using ElmamounAmine_MVC.Entities;
using ElmamounAmine_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ElmamounAmine_MVC.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // =====================================
            // 1. STATISTIQUES DU STOCK
            // =====================================

            ViewBag.TotalProduits =
                await _context.Produits.CountAsync();

            ViewBag.TotalFournisseurs =
                await _context.Fournisseurs.CountAsync();

            ViewBag.TotalMouvements =
                await _context.MouvementsStock.CountAsync();

            ViewBag.ProduitsEnAlerte =
                await _context.Produits.CountAsync(
                    p => p.QuantiteStock <= p.SeuilAlerte);

            ViewBag.ValeurStock =
                await _context.Produits.SumAsync(
                    p => p.PrixUnitaire * p.QuantiteStock);

            // =====================================
            // 2. DERNIERS MOUVEMENTS
            // =====================================

            ViewBag.DerniersMouvements =
                await _context.MouvementsStock
                    .Include(m => m.Produit)
                    .OrderByDescending(m => m.DateMouvement)
                    .Take(5)
                    .ToListAsync();

            // =====================================
            // 3. PRODUITS EN ALERTE
            // =====================================

            ViewBag.ListeProduitsEnAlerte =
                await _context.Produits
                    .Include(p => p.Categorie)
                    .Where(p => p.QuantiteStock <= p.SeuilAlerte)
                    .OrderBy(p => p.QuantiteStock)
                    .ToListAsync();

            // =====================================
            // 4. STATISTIQUES DES COMMANDES
            // =====================================

            ViewBag.TotalCommandes =
                await _context.CommandesAchat.CountAsync();

            ViewBag.CommandesEnAttente =
                await _context.CommandesAchat.CountAsync(
                    c => c.Statut == StatutCommande.EnAttente);

            ViewBag.CommandesValidees =
                await _context.CommandesAchat.CountAsync(
                    c => c.Statut == StatutCommande.Validee);

            ViewBag.CommandesLivrees =
                await _context.CommandesAchat.CountAsync(
                    c => c.Statut == StatutCommande.Livree);

            // =====================================
            // 5. MONTANT TOTAL DES ACHATS
            // =====================================

            ViewBag.MontantAchats =
                await _context.CommandesAchat
                    .Where(c => c.Statut != StatutCommande.Annulee)
                    .SumAsync(c => (decimal?)c.MontantTotal) ?? 0m;

            // =====================================
            // 6. DERNIERES COMMANDES
            // =====================================

            ViewBag.DernieresCommandes =
                await _context.CommandesAchat
                    .Include(c => c.Fournisseur)
                    .OrderByDescending(c => c.DateCommande)
                    .Take(5)
                    .ToListAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
