using FoodHub.Data;
using FoodHub.Models;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers;

public class ReviewsController : Controller
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewFormViewModel vm)
    {
        var slug = await _db.Restaurants
            .AsNoTracking()
            .Where(r => r.Id == vm.RestaurantId)
            .Select(r => r.Slug)
            .FirstOrDefaultAsync();

        if (slug is null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            var messages = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Invalid value." : e.ErrorMessage)
                .Distinct();

            TempData["Error"] = string.Join(" ", messages);
            return RedirectToRoute("restaurant", new { slug });
        }

        _db.Reviews.Add(new Review
        {
            RestaurantId = vm.RestaurantId,
            CustomerName = vm.CustomerName.Trim(),
            Rating = vm.Rating,
            Comment = string.IsNullOrWhiteSpace(vm.Comment) ? null : vm.Comment.Trim(),
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = "Thanks for your review!";
        return RedirectToRoute("restaurant", new { slug });
    }
}
