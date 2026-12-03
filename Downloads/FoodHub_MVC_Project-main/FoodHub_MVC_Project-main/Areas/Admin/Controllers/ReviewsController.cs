using FoodHub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Areas.Admin.Controllers;

[Area("Admin")]
public class ReviewsController : Controller
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(int? restaurantId)
    {
        var query = _db.Reviews
            .AsNoTracking()
            .Include(r => r.Restaurant)
            .AsQueryable();

        if (restaurantId is not null)
            query = query.Where(r => r.RestaurantId == restaurantId);

        var reviews = await query
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .ToListAsync();

        ViewBag.Restaurants = await _db.Restaurants.AsNoTracking().OrderBy(r => r.Name).ToListAsync();
        ViewBag.SelectedRestaurantId = restaurantId;

        return View(reviews);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _db.Reviews
            .AsNoTracking()
            .Include(r => r.Restaurant)
            .FirstOrDefaultAsync(r => r.Id == id);

        return review is null ? NotFound() : View(review);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review is null)
            return NotFound();

        var restaurantId = review.RestaurantId;
        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Review deleted.";
        return RedirectToAction(nameof(Index), new { restaurantId });
    }
}
