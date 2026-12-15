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

    // Inyección de dependencias: el contenedor entrega los repositorios por el constructor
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

    // Validación del lado del servidor: el ISBN no se puede repetir
    private async Task ValidarIsbnDuplicado(Libro libro)
    {
        if (string.IsNullOrWhiteSpace(libro.Isbn)) return;
        var repetidos = await _libros.FindAsync(l => l.Isbn == libro.Isbn && l.Id != libro.Id);
        if (repetidos.Any())
            ModelState.AddModelError(nameof(Libro.Isbn), "Ya existe un libro registrado con ese ISBN");
    }

    // GET: /Libros
    [HttpGet]
    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Busqueda = q;
        return View((await _libros.BuscarAsync(q)).ToList());
    }

    // GET: /Libros/Details/5
    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _libros.GetDetalleAsync(id.Value);
        if (libro == null) return NotFound();
        return View(libro);
    }

    // GET: /Libros/Create  (muestra el formulario vacío)
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarListas();
        return View(new Libro());
    }

    // POST: /Libros/Create  (recibe el formulario y lo guarda)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Titulo,Isbn,Precio,Stock,StockMinimo,AutorId,CategoriaId")] Libro libro)
    {
        await ValidarIsbnDuplicado(libro);

        if (!ModelState.IsValid)
        {
            await CargarListas(libro.AutorId, libro.CategoriaId);
            return View(libro);
        }

        await _libros.AddAsync(libro);
        TempData["Exito"] = $"El libro \"{libro.Titulo}\" se registró correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Libros/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _libros.GetByIdAsync(id.Value);
        if (libro == null) return NotFound();
        await CargarListas(libro.AutorId, libro.CategoriaId);
        return View(libro);
    }

    // POST: /Libros/Edit/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,Isbn,Precio,Stock,StockMinimo,AutorId,CategoriaId")] Libro libro)
    {
        if (id != libro.Id) return NotFound();

        await ValidarIsbnDuplicado(libro);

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
        TempData["Exito"] = $"El libro \"{existente.Titulo}\" se actualizó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Libros/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _libros.GetDetalleAsync(id.Value);
        if (libro == null) return NotFound();
        return View(libro);
    }

    // POST: /Libros/Delete/5
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var libro = await _libros.GetByIdAsync(id);
        if (libro != null)
        {
            if (await _libros.DeleteAsync(libro))
                TempData["Exito"] = "El libro se eliminó correctamente.";
            else
                TempData["Error"] = "No se puede eliminar: el libro tiene ventas registradas.";
        }
        return RedirectToAction(nameof(Index));
    }
}
