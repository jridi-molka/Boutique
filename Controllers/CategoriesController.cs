using Boutique.Services;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers;

public class CategoriesController : Controller
{
    private readonly ICategorieService _service;

    public CategoriesController(ICategorieService service)
    {
        _service = service;
    }

    // GET /Categories
    public async Task<IActionResult> Index()
    {
        var categories = await _service.ListerAsync();
        return View(categories);
    }
}