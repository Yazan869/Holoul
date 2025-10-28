using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Holoul.Models;
using Microsoft.EntityFrameworkCore;
using Holoul.Areas.Identity.Data;
using GenerativeAI;

namespace Holoul.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly EDbContext _context;
    private readonly GeminiService _geminiService;

    public HomeController(ILogger<HomeController> logger, EDbContext context, GeminiService geminiService)
    {
        _logger = logger;
        _context = context;
        _geminiService = geminiService;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categorys.ToListAsync();
        var usersCount = await _context.Users.CountAsync();
        var categoriesCount = await _context.Categorys.CountAsync();

        var viewModel = new HomeViewModel
        {
            Categories = categories,
            UsersCount = usersCount,
            CategoriesCount = categoriesCount
        };

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult About()
    {
        return View();
    }
    public IActionResult contact()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult contact(FeedBack feedback)
    {
        if (ModelState.IsValid)
        {
            try
            {
                _context.FeedBacks.Add(feedback);
                _context.SaveChanges();
                ViewBag.SuccessMessage = "Thank you for your feedback!";
                ModelState.Clear();
                return View(new FeedBack());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                ViewBag.Errormsg = "Something went wrong!";
                return View(feedback);
            }
        }
        return View(feedback);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
