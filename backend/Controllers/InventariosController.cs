
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Semana4_Tarea1.Data;
using Semana4_Tarea1.Models;

public class InventariosController : Controller
{
    private readonly ApplicationDbContext _context;

    public InventariosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: INVENTARIOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Inventarios.ToListAsync());
    }

    // GET: INVENTARIOS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var inventario = await _context.Inventarios
            .FirstOrDefaultAsync(m => m.Id == id);
        if (inventario == null)
        {
            return NotFound();
        }

        return View(inventario);
    }

    // GET: INVENTARIOS/Create
    public IActionResult Create()
    {
        ViewBag.ProductoId = new SelectList(_context.Productos, "Id", "Nombre");
        ViewBag.AlmacenId = new SelectList(_context.Almacenes, "Id", "CodigoAlmacen");
        return View();
    }

    // POST: INVENTARIOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,ProductoId,AlmacenId,Cantidad,FechaIngreso,Producto,Almacen,Movimientos")] Inventario inventario)
    {
        if (ModelState.IsValid)
        {
            _context.Add(inventario);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(inventario);
    }

    // GET: INVENTARIOS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var inventario = await _context.Inventarios.FindAsync(id);
        if (inventario == null)
        {
            return NotFound();
        }
        ViewBag.ProductoId = new SelectList(_context.Productos, "Id", "Nombre", inventario.ProductoId);
        ViewBag.AlmacenId = new SelectList(_context.Almacenes, "Id", "CodigoAlmacen", inventario.AlmacenId);
        return View(inventario);
    }

    // POST: INVENTARIOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,ProductoId,AlmacenId,Cantidad,FechaIngreso,Producto,Almacen,Movimientos")] Inventario inventario)
    {
        if (id != inventario.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(inventario);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InventarioExists(inventario.Id))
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
        return View(inventario);
    }

    // GET: INVENTARIOS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var inventario = await _context.Inventarios
            .FirstOrDefaultAsync(m => m.Id == id);
        if (inventario == null)
        {
            return NotFound();
        }

        return View(inventario);
    }

    // POST: INVENTARIOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var inventario = await _context.Inventarios.FindAsync(id);
        if (inventario != null)
        {
            _context.Inventarios.Remove(inventario);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool InventarioExists(int? id)
    {
        return _context.Inventarios.Any(e => e.Id == id);
    }
}
