using Libreria.Interfaces;
using Libreria.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Libreria.Controllers;

public class LibrosController : Controller
{
    private readonly ILibroRepository _libros;
    private readonly IRepository<Autor> _autores;
    private readonly IRepository<Categoria> _categorias;

    public LibrosController(ILibroRepository libros, IRepository<Autor> autores, IRepository<Categoria> categorias)
    {
        _libros = libros;
        _autores = autores;
        _categorias = categorias;
    }

    private async Task CargarListas(int? autorId = null, int? categoriaId = null)
    {
        ViewBag.Autores = new SelectList((await _autores.GetAllAsync()).OrderBy(a => a.Nombre), "Id", "Nombre", autorId);
        ViewBag.Categorias = new SelectList((await _categorias.GetAllAsync()).OrderBy(c => c.Nombre), "Id", "Nombre", categoriaId);
    }

    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Busqueda = q;
        return View((await _libros.BuscarAsync(q)).ToList());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _libros.GetDetalleAsync(id.Value);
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
        await _libros.AddAsync(libro);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _libros.GetByIdAsync(id.Value);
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

        // Se actualiza el libro existente para no perder la editorial, que este formulario no edita
        var existente = await _libros.GetByIdAsync(id);
        if (existente == null) return NotFound();
        existente.Titulo = libro.Titulo;
        existente.Isbn = libro.Isbn;
        existente.Precio = libro.Precio;
        existente.Stock = libro.Stock;
        existente.StockMinimo = libro.StockMinimo;
        existente.AutorId = libro.AutorId;
        existente.CategoriaId = libro.CategoriaId;

        await _libros.UpdateAsync(existente);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _libros.GetDetalleAsync(id.Value);
        if (libro == null) return NotFound();
        return View(libro);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var libro = await _libros.GetByIdAsync(id);
        if (libro != null && !await _libros.DeleteAsync(libro))
            TempData["Error"] = "No se puede eliminar: el libro tiene ventas registradas.";
        return RedirectToAction(nameof(Index));
    }
}
