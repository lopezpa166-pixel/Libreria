using Libreria.Data;
using Libreria.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Controllers;

public class LibrosController : Controller
{
    private readonly AppDbContext _db;
    public LibrosController(AppDbContext db) => _db = db;

    private async Task CargarListas(int? autorId = null, int? categoriaId = null)
    {
        ViewBag.Autores = new SelectList(await _db.Autores.OrderBy(a => a.Nombre).ToListAsync(), "Id", "Nombre", autorId);
        ViewBag.Categorias = new SelectList(await _db.Categorias.OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre", categoriaId);
    }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Libros.Include(l => l.Autor).Include(l => l.Categoria).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(l => EF.Functions.ILike(l.Titulo, $"%{q}%"));
        ViewBag.Busqueda = q;
        return View(await query.OrderBy(l => l.Titulo).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _db.Libros.Include(l => l.Autor).Include(l => l.Categoria)
            .FirstOrDefaultAsync(l => l.Id == id);
        if (libro == null) return NotFound();
        return View(libro);
    }

    public async Task<IActionResult> Create()
    {
        await CargarListas();
        return View(new Libro());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Titulo,Isbn,Precio,Stock,StockMinimo,AutorId,CategoriaId")] Libro libro)
    {
        if (!ModelState.IsValid)
        {
            await CargarListas(libro.AutorId, libro.CategoriaId);
            return View(libro);
        }
        _db.Add(libro);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _db.Libros.FindAsync(id);
        if (libro == null) return NotFound();
        await CargarListas(libro.AutorId, libro.CategoriaId);
        return View(libro);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,Isbn,Precio,Stock,StockMinimo,AutorId,CategoriaId")] Libro libro)
    {
        if (id != libro.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            await CargarListas(libro.AutorId, libro.CategoriaId);
            return View(libro);
        }
        _db.Update(libro);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _db.Libros.Include(l => l.Autor).FirstOrDefaultAsync(l => l.Id == id);
        if (libro == null) return NotFound();
        return View(libro);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var libro = await _db.Libros.FindAsync(id);
        if (libro != null)
        {
            _db.Libros.Remove(libro);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
