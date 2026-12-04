using FOODHUB.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FOODHUB.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController(FoodHubDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.CategoryCount = await dbContext.Categories.CountAsync();
        ViewBag.RestaurantCount = await dbContext.Restaurants.CountAsync();
        return View();
    }
}
