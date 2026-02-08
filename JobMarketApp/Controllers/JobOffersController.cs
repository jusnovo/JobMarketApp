using JobMarketApp.Data;
using JobMarketApp.Models;
using JobMarketApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace JobMarketApp.Controllers
{
    public class JobOffersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly JobImportService _importService;
        private readonly UserManager<IdentityUser> _userManager;


        public JobOffersController(
            ApplicationDbContext context,
            JobImportService importService,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _importService = importService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var offers = await _context.JobOffers
                .Include(j => j.Company)
                .Include(j => j.Technologies)
                .OrderByDescending(j => j.DatePosted)
                .ToListAsync();

            var userId = _userManager.GetUserId(User);

            var favouriteIds = await _context.FavouriteOffers
                .Where(f => f.UserId == userId)
                .Select(f => f.JobOfferId)
                .ToListAsync();

            ViewData["Favourites"] = favouriteIds;

            return View(offers);
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobOffer = await _context.JobOffers
                .Include(j => j.Company)
                .Include(j => j.Technologies)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (jobOffer == null)
            {
                return NotFound();
            }

            return View(jobOffer);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
 
            ViewData["CompanyID"] = new SelectList(_context.Companies.OrderBy(c => c.Name), "Id", "Name");

            ViewBag.Technologies = _context.Technologies.ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,Level,SalaryMin,SalaryMax,CompanyID")] JobOffer jobOffer, int[] selectedTechs)
        {
            ModelState.Remove("Company");
            ModelState.Remove("Technologies");
            ModelState.Remove("JobOfferTechnologies");

            if (ModelState.IsValid)
            {
                jobOffer.DatePosted = DateTime.Now;

                if (selectedTechs != null)
                {
                    foreach (var techId in selectedTechs)
                    {
                        var tech = await _context.Technologies.FindAsync(techId);

                        if (tech != null)
                        {
                            jobOffer.Technologies.Add(tech);
                        }
                    }
                }

                _context.Add(jobOffer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CompanyID"] = new SelectList(_context.Companies.OrderBy(c => c.Name), "Id", "Name", jobOffer.CompanyID);
            ViewBag.Technologies = _context.Technologies.ToList();
            return View(jobOffer);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobOffer = await _context.JobOffers
                .Include(j => j.Technologies) 
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jobOffer == null)
            {
                return NotFound();
            }

            ViewData["CompanyID"] = new SelectList(_context.Companies.OrderBy(c => c.Name), "Id", "Name", jobOffer.CompanyID);
            ViewBag.Technologies = _context.Technologies.ToList();
            ViewBag.SelectedTechIds = jobOffer.Technologies.Select(t => t.Id).ToList();
            return View(jobOffer);
        }

    
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditConfirmed(int id, [Bind("Id,Title,Description,Level,SalaryMin,SalaryMax,CompanyID")] JobOffer jobOffer, int[] selectedTechs)
        {
            if (id != jobOffer.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Company");
            ModelState.Remove("Technologies");
    
            if (ModelState.IsValid)
            {
                try
                {
                    var offerToUpdate = await _context.JobOffers
                        .Include(j => j.Technologies)
                        .FirstOrDefaultAsync(j => j.Id == id);

                    if (offerToUpdate == null)
                    {
                        return NotFound();
                    }

                    offerToUpdate.Title = jobOffer.Title;
                    offerToUpdate.Description = jobOffer.Description;
                    offerToUpdate.Level = jobOffer.Level;
                    offerToUpdate.SalaryMin = jobOffer.SalaryMin;
                    offerToUpdate.SalaryMax = jobOffer.SalaryMax;
                    offerToUpdate.CompanyID = jobOffer.CompanyID;
                    offerToUpdate.DatePosted = DateTime.Now; 

                    offerToUpdate.Technologies.Clear();

                    if (selectedTechs != null)
                    {
                        foreach (var techId in selectedTechs)
                        {
                            var tech = await _context.Technologies.FindAsync(techId);
                            if (tech != null)
                            {
                                offerToUpdate.Technologies.Add(tech);
                            }
                        }
                    }
                    _context.Update(offerToUpdate);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JobOfferExists(jobOffer.Id))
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
            ViewData["CompanyID"] = new SelectList(_context.Companies.OrderBy(c => c.Name), "Id", "Name", jobOffer.CompanyID);
            ViewBag.Technologies = _context.Technologies.ToList();
            ViewBag.SelectedTechIds = selectedTechs?.ToList() ?? new List<int>();
            return View("Edit", jobOffer);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobOffer = await _context.JobOffers
                .Include(j => j.Company)
                .Include(j => j.Technologies)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jobOffer == null)
            {
                return NotFound();
            }

            return View(jobOffer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jobOffer = await _context.JobOffers.FindAsync(id);

            if (jobOffer != null)
            {
                _context.JobOffers.Remove(jobOffer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import()
        {
            await _importService.ImportAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JobOfferExists(int id)
        {
            return _context.JobOffers.Any(e => e.Id == id);
        }

    }
}
