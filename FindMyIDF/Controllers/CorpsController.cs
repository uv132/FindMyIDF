
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class CorpsController : Controller
{
    private readonly AppDbContext _context;

    public CorpsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: CORPSS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Corps.ToListAsync());
    }

    // GET: CORPSS/פרטים/5
    public async Task<IActionResult> פרטים(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var corps = await _context.Corps
            .FirstOrDefaultAsync(m => m.Id == id);
        if (corps == null)
        {
            return NotFound();
        }

        return View(corps);
    }

    // GET: CORPSS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CORPSS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more פרטים, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Roles")] Corps corps)
    {
        if (ModelState.IsValid)
        {
            _context.Add(corps);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(corps);
    }

    // GET: CORPSS/עריכה/5
    public async Task<IActionResult> עריכה(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var corps = await _context.Corps.FindAsync(id);
        if (corps == null)
        {
            return NotFound();
        }
        return View(corps);
    }

    // POST: CORPSS/עריכה/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more פרטים, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> עריכה(int? id, [Bind("Id,Name,Roles")] Corps corps)
    {
        if (id != corps.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(corps);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CorpsExists(corps.Id))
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
        return View(corps);
    }

    // GET: CORPSS/מחיקה/5
    public async Task<IActionResult> מחיקה(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var corps = await _context.Corps
            .FirstOrDefaultAsync(m => m.Id == id);
        if (corps == null)
        {
            return NotFound();
        }

        return View(corps);
    }

    // POST: CORPSS/מחיקה/5
    [HttpPost, ActionName("מחיקה")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> מחיקהConfirmed(int? id)
    {
        var corps = await _context.Corps.FindAsync(id);
        if (corps != null)
        {
            _context.Corps.Remove(corps);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CorpsExists(int? id)
    {
        return _context.Corps.Any(e => e.Id == id);
    }
}
