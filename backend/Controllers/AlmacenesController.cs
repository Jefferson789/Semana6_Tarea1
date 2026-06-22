
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semana4_Tarea1.Models;
using Semana4_Tarea1.Data;

public class AlmacenesController : Controller
{
    private readonly ApplicationDbContext _context;

    public AlmacenesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ALMACENS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Almacenes.ToListAsync());
    }

    // GET: ALMACENS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var almacen = await _context.Almacenes
            .FirstOrDefaultAsync(m => m.Id == id);
        if (almacen == null)
        {
            return NotFound();
        }

        return View(almacen);
    }

    // GET: ALMACENS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ALMACENS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,CodigoAlmacen,Ubicacion,CapacidadMaxima,Estado,Inventarios")] Almacen almacen)
    {
        if (ModelState.IsValid)
        {
            _context.Add(almacen);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(almacen);
    }

    // GET: ALMACENS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var almacen = await _context.Almacenes.FindAsync(id);
        if (almacen == null)
        {
            return NotFound();
        }
        return View(almacen);
    }

    // POST: ALMACENS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,CodigoAlmacen,Ubicacion,CapacidadMaxima,Estado,Inventarios")] Almacen almacen)
    {
        if (id != almacen.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(almacen);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AlmacenExists(almacen.Id))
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
        return View(almacen);
    }

    // GET: ALMACENS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var almacen = await _context.Almacenes
            .FirstOrDefaultAsync(m => m.Id == id);
        if (almacen == null)
        {
            return NotFound();
        }

        return View(almacen);
    }

    // POST: ALMACENS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var almacen = await _context.Almacenes.FindAsync(id);
        if (almacen != null)
        {
            _context.Almacenes.Remove(almacen);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AlmacenExists(int? id)
    {
        return _context.Almacenes.Any(e => e.Id == id);
    }
}
