
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Semana4_Tarea1.Data;
using Semana4_Tarea1.Models;

public class MovimientosController : Controller
{
    private readonly ApplicationDbContext _context;

    public MovimientosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: MOVIMIENTOS
    public async Task<IActionResult> Index()    
    {
        var movimientos = await _context.Movimientos
                .Include(m => m.Inventario).ThenInclude(i => i.Producto)
                .Include(m => m.Inventario).ThenInclude(i => i.Almacen)
                .Include(m => m.Proveedor)
                .ToListAsync();
        return View(movimientos);
    }

    // GET: MOVIMIENTOS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var movimiento = await _context.Movimientos
            .Include(m => m.Inventario).ThenInclude(i => i.Producto)
            .Include(m => m.Inventario).ThenInclude(i => i.Almacen)
            .Include(m => m.Proveedor)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movimiento == null) return NotFound();

        return View(movimiento);
    }

    // GET: MOVIMIENTOS/Create
    public IActionResult Create()
    {
        ViewBag.InventarioId = new SelectList(
               _context.Inventarios
                   .Include(i => i.Producto)
                   .Include(i => i.Almacen)
                   .ToList(),
               "Id",
               "DisplayText"
           );

        ViewBag.ProveedorId = new SelectList(
            _context.Proveedores.ToList(),
            "Id",
            "NombreEmpresa"
        );

        return View();
    }

    // POST: MOVIMIENTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,InventarioId,ProveedorId,TipoMovimiento,FechaMovimiento,Inventario,Proveedor")] Movimiento movimiento)
    {
        if (ModelState.IsValid)
        {
            _context.Add(movimiento);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
       
        ViewBag.InventarioId = new SelectList(
            _context.Inventarios
                .Include(i => i.Producto)
                .Include(i => i.Almacen)
                .ToList(),
            "Id",
            "DisplayText",
            movimiento.InventarioId
        );

        ViewBag.ProveedorId = new SelectList(
            _context.Proveedores.ToList(),
            "Id",
            "NombreEmpresa",
            movimiento.ProveedorId
        );

        return View(movimiento);
    }

    // GET: MOVIMIENTOS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var movimiento = await _context.Movimientos.FindAsync(id);
        if (movimiento == null) return NotFound();

        ViewBag.InventarioId = new SelectList(
                _context.Inventarios
                    .Include(i => i.Producto)
                    .Include(i => i.Almacen)
                    .ToList(),
                "Id",
                "DisplayText",
                movimiento.InventarioId
            );

        ViewBag.ProveedorId = new SelectList(
            _context.Proveedores.ToList(),
            "Id",
            "NombreEmpresa",
            movimiento.ProveedorId
        );

        return View(movimiento);
    }

    // POST: MOVIMIENTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,InventarioId,ProveedorId,TipoMovimiento,FechaMovimiento,Inventario,Proveedor")] Movimiento movimiento)
    {
        if (id != movimiento.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(movimiento);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovimientoExists(movimiento.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
       
        ViewBag.InventarioId = new SelectList(
            _context.Inventarios
                .Include(i => i.Producto)
                .Include(i => i.Almacen)
                .ToList(),
            "Id",
            "DisplayText",
            movimiento.InventarioId
        );

        ViewBag.ProveedorId = new SelectList(
            _context.Proveedores.ToList(),
            "Id",
            "NombreEmpresa",
            movimiento.ProveedorId
        );

        return View(movimiento);
    }

    // GET: MOVIMIENTOS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var movimiento = await _context.Movimientos
            .Include(m => m.Inventario).ThenInclude(i => i.Producto)
            .Include(m => m.Inventario).ThenInclude(i => i.Almacen)
            .Include(m => m.Proveedor)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movimiento == null) return NotFound();

        return View(movimiento);
    }

    // POST: MOVIMIENTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var movimiento = await _context.Movimientos.FindAsync(id);
        if (movimiento != null)
        {
            _context.Movimientos.Remove(movimiento);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool MovimientoExists(int id)
    {
        return _context.Movimientos.Any(e => e.Id == id);
    }

}
