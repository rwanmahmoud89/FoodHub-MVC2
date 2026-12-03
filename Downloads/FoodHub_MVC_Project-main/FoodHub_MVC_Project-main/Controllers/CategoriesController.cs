using FoodHub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers;

public class CategoriesController : Controller
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _db.Categories
            .AsNoTracking()
            .Include(c => c.Restaurants)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    public async Task<IActionResult> Details(int id)
    {
        var category = await _db.Categories
            .AsNoTracking()
            .Include(c => c.Restaurants).ThenInclude(r => r.Reviews)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return NotFound();

        category.Restaurants = category.Restaurants.OrderByDescending(r => r.IsOpen).ThenBy(r => r.Name).ToList();
        foreach (var restaurant in category.Restaurants)
            restaurant.Category = category;

        return View(category);
    }
}
