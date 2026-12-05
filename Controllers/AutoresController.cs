using Libreria.Data;
using Libreria.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Controllers;

public class AutoresController : Controller
{
    private readonly AppDbContext _db;
    public AutoresController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Autores.OrderBy(x => x.Nombre).ToListAsync());

    public IActionResult Create() => View(new Autor());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombre,Nacionalidad")] Autor model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var model = await _db.Autores.FindAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Nacionalidad")] Autor model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);
        _db.Update(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var model = await _db.Autores.FindAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _db.Autores.FindAsync(id);
        if (model != null)
        {
            try
            {
                _db.Autores.Remove(model);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "No se puede eliminar: tiene libros asociados.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
