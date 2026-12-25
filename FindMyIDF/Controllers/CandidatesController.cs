using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class CandidatesController : Controller
{
    private readonly AppDbContext _context;

    public CandidatesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Candidates
    public async Task<IActionResult> Index()
    {
        return View(await _context.Candidates.Include(c => c.FavoriteRole).ToListAsync());
    }

    // GET: Candidates/פרטים/5
    public async Task<IActionResult> פרטים(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var candidate = await _context.Candidates
            .Include(c => c.FavoriteRole)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (candidate == null)
        {
            return NotFound();
        }

        return View(candidate);
    }

    // GET: Candidates/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Candidates/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FullName,Dapar,YomHameaScore,FavoriteRoleId")] Candidate candidate)
    {
        if (ModelState.IsValid)
        {
            _context.Add(candidate);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(candidate);
    }

    // GET: Candidates/עריכה/5
    public async Task<IActionResult> עריכה(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var candidate = await _context.Candidates.FindAsync(id);
        if (candidate == null)
        {
            return NotFound();
        }
        return View(candidate);
    }

    // POST: Candidates/עריכה/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> עריכה(int? id, [Bind("Id,FullName,Dapar,YomHameaScore,FavoriteRoleId")] Candidate candidate)
    {
        if (id != candidate.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(candidate);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CandidateExists(candidate.Id))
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
        return View(candidate);
    }

    // GET: Candidates/מחיקה/5
    public async Task<IActionResult> מחיקה(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var candidate = await _context.Candidates
            .Include(c => c.FavoriteRole)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (candidate == null)
        {
            return NotFound();
        }

        return View(candidate);
    }

    // POST: Candidates/מחיקה/5
    [HttpPost, ActionName("מחיקה")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> מחיקהConfirmed(int? id)
    {
        var candidate = await _context.Candidates.FindAsync(id);
        if (candidate != null)
        {
            _context.Candidates.Remove(candidate);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CandidateExists(int? id)
    {
        return _context.Candidates.Any(e => e.Id == id);
    }
}