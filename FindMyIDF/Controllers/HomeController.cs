using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var roles = _context.MilitaryRoles
            .Include(r => r.Corps)
            .Include(r => r.Keywords)
            .ToList();

        return View(roles);
    }
}