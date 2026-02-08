using JobMarketApp.Data;
using JobMarketApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobMarketApp.Controllers
{

    [Authorize(Roles = "User")]

    public class FavouritesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public FavouritesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var favourites = await _context.FavouriteOffers
                .Where(f => f.UserId == userId)
                .Include(f => f.JobOffer)
                .ThenInclude(j => j.Company)
                .ToListAsync();

            return View(favourites);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int jobOfferId)
        {
            var userId = _userManager.GetUserId(User);

            var exists = await _context.FavouriteOffers
                .AnyAsync(f => f.UserId == userId && f.JobOfferId == jobOfferId);

            if (!exists)
            {
                var favourite = new FavouriteOffer
                {
                    UserId = userId,
                    JobOfferId = jobOfferId
                };
                _context.Add(favourite);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", "JobOffers");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int? id, int? jobOfferId)
        {
            var userId = _userManager.GetUserId(User);
            FavouriteOffer? favourite = null;

            if (id.HasValue)
            {
                favourite = await _context.FavouriteOffers
                    .FirstOrDefaultAsync(f => f.Id == id.Value && f.UserId == userId);
            }
            else if (jobOfferId.HasValue)
            {
                favourite = await _context.FavouriteOffers
                    .FirstOrDefaultAsync(f => f.JobOfferId == jobOfferId.Value && f.UserId == userId);
            }

            if (favourite != null)
            {
                _context.FavouriteOffers.Remove(favourite);
                await _context.SaveChangesAsync();
            }

            var referer = Request.Headers["Referer"].ToString();

            if (string.IsNullOrEmpty(referer))
            {
                return RedirectToAction("Index", "JobOffers");
            }

            return Redirect(referer);
        }
    }
}