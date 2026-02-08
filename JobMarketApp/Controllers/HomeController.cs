using System.Diagnostics;
using JobMarketApp.Models;
using JobMarketApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobMarketApp.Controllers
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
            var model = new DashboardViewModel
            {
                CompaniesCount = await _context.Companies.CountAsync(),
                JobOffersCount = await _context.JobOffers.CountAsync(),
                TechnologiesCount = await _context.Technologies.CountAsync(),

                LatestOffers = await _context.JobOffers
                    .Include(j => j.Company)
                    .OrderByDescending(j => j.Id)
                    .Take(5)
                    .ToListAsync()
            };

            var levelCounts = await _context.JobOffers
                .GroupBy(j => j.Level)
                .Select(g => new { Level = g.Key.ToString(), Count = g.Count() })
                .ToDictionaryAsync(x => x.Level, x => x.Count);

            model.LevelDistribution = levelCounts;

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
