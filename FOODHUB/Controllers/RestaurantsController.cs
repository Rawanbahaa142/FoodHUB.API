using FOODHUB.Data;
using FOODHUB.Filters;
using FOODHUB.Models;
using FOODHUB.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FOODHUB.Controllers;

[TypeFilter(typeof(RestaurantLoggingFilter))]
public class RestaurantsController(FoodHubDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        var restaurants = await dbContext.Restaurants
            .AsNoTracking()
            .Include(restaurant => restaurant.Category)
            .OrderBy(restaurant => restaurant.Name)
            .ToListAsync();

        return View(restaurants);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var restaurant = await dbContext.Restaurants
            .AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id);

        return restaurant is null ? NotFound() : View(restaurant);
    }

    public async Task<IActionResult> Create()
    {
        var model = new RestaurantFormViewModel();
        await PopulateCategoriesAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RestaurantFormViewModel model)
    {
        await ValidateCategoryAsync(model);
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model);
            return View(model);
        }

        dbContext.Restaurants.Add(new Restaurant
        {
            Name = model.Name,
            Address = model.Address,
            CategoryId = model.CategoryId
        });
        await dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var restaurant = await dbContext.Restaurants.FindAsync(id);
        if (restaurant is null)
        {
            return NotFound();
        }

        var model = new RestaurantFormViewModel
        {
            Id = restaurant.Id,
            Name = restaurant.Name,
            Address = restaurant.Address,
            CategoryId = restaurant.CategoryId
        };
        await PopulateCategoriesAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RestaurantFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        await ValidateCategoryAsync(model);
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model);
            return View(model);
        }

        var restaurant = await dbContext.Restaurants.FindAsync(id);
        if (restaurant is null)
        {
            return NotFound();
        }

        restaurant.Name = model.Name;
        restaurant.Address = model.Address;
        restaurant.CategoryId = model.CategoryId;
        await dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var restaurant = await dbContext.Restaurants
            .AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id);

        return restaurant is null ? NotFound() : View(restaurant);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var restaurant = await dbContext.Restaurants.FindAsync(id);
        if (restaurant is null)
        {
            return NotFound();
        }

        dbContext.Restaurants.Remove(restaurant);
        await dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesAsync(RestaurantFormViewModel model)
    {
        model.Categories = await dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .Select(category => new SelectListItem(category.Name, category.Id.ToString()))
            .ToListAsync();
    }

    private async Task ValidateCategoryAsync(RestaurantFormViewModel model)
    {
        if (model.CategoryId > 0 && !await dbContext.Categories.AnyAsync(category => category.Id == model.CategoryId))
        {
            ModelState.AddModelError(nameof(model.CategoryId), "The selected category does not exist.");
        }
    }
}
