
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class MilitaryRolesController : Controller
{
    private readonly AppDbContext _context;

    public MilitaryRolesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: MILITARYROLES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.MilitaryRoles.ToListAsync());
    }

    // GET: MILITARYROLES/פרטים/5
    public async Task<IActionResult> פרטים(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var militaryRole = await _context.MilitaryRoles
    .Include(m => m.Corps)
    .FirstOrDefaultAsync(m => m.Id == id);
        if (militaryRole == null)
        {
            return NotFound();
        }

        return View(militaryRole);
    }

    // GET: MILITARYROLES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MILITARYROLES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more פרטים, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,RoleName,Description,MinDapar,MinYomHameaScore,CorpsId,Corps,Keywords")] MilitaryRole militaryrole)
    {
        if (ModelState.IsValid)
        {
            _context.Add(militaryrole);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(militaryrole);
    }

    // GET: MILITARYROLES/עריכה/5
    public async Task<IActionResult> עריכה(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var militaryrole = await _context.MilitaryRoles.FindAsync(id);
        if (militaryrole == null)
        {
            return NotFound();
        }
        return View(militaryrole);
    }

    // POST: MILITARYROLES/עריכה/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more פרטים, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> עריכה(int? id, [Bind("Id,RoleName,Description,MinDapar,MinYomHameaScore,CorpsId,Corps,Keywords")] MilitaryRole militaryrole)
    {
        if (id != militaryrole.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(militaryrole);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MilitaryRoleExists(militaryrole.Id))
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
        return View(militaryrole);
    }

    // GET: MILITARYROLES/מחיקה/5
    public async Task<IActionResult> מחיקה(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var militaryrole = await _context.MilitaryRoles
            .FirstOrDefaultAsync(m => m.Id == id);
        if (militaryrole == null)
        {
            return NotFound();
        }

        return View(militaryrole);
    }

    // POST: MILITARYROLES/מחיקה/5
    [HttpPost, ActionName("מחיקה")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> מחיקהConfirmed(int? id)
    {
        var militaryrole = await _context.MilitaryRoles.FindAsync(id);
        if (militaryrole != null)
        {
            _context.MilitaryRoles.Remove(militaryrole);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MilitaryRoleExists(int? id)
    {
        return _context.MilitaryRoles.Any(e => e.Id == id);
    }
}
