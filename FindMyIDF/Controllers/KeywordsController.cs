
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class KeywordsController : Controller
{
    private readonly AppDbContext _context;

    public KeywordsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: KEYWORDS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Keywords.ToListAsync());
    }

    // GET: KEYWORDS/פרטים/5
    public async Task<IActionResult> פרטים(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var keyword = await _context.Keywords
            .FirstOrDefaultAsync(m => m.Id == id);
        if (keyword == null)
        {
            return NotFound();
        }

        return View(keyword);
    }

    // GET: KEYWORDS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: KEYWORDS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more פרטים, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Word,Roles")] Keyword keyword)
    {
        if (ModelState.IsValid)
        {
            _context.Add(keyword);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(keyword);
    }

    // GET: KEYWORDS/עריכה/5
    public async Task<IActionResult> עריכה(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var keyword = await _context.Keywords.FindAsync(id);
        if (keyword == null)
        {
            return NotFound();
        }
        return View(keyword);
    }

    // POST: KEYWORDS/עריכה/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more פרטים, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> עריכה(int? id, [Bind("Id,Word,Roles")] Keyword keyword)
    {
        if (id != keyword.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(keyword);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KeywordExists(keyword.Id))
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
        return View(keyword);
    }

    // GET: KEYWORDS/מחיקה/5
    public async Task<IActionResult> מחיקה(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var keyword = await _context.Keywords
            .FirstOrDefaultAsync(m => m.Id == id);
        if (keyword == null)
        {
            return NotFound();
        }

        return View(keyword);
    }

    // POST: KEYWORDS/מחיקה/5
    [HttpPost, ActionName("מחיקה")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> מחיקהConfirmed(int? id)
    {
        var keyword = await _context.Keywords.FindAsync(id);
        if (keyword != null)
        {
            _context.Keywords.Remove(keyword);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool KeywordExists(int? id)
    {
        return _context.Keywords.Any(e => e.Id == id);
    }
}
