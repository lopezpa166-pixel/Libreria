using Libreria.Interfaces;
using Libreria.Models;
using Libreria.ViewModels;
using Microsoft.AspNetCore.Authorization;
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

    // Llena las listas desplegables del ViewModel
    private async Task CargarListas(LibroFormViewModel vm)
    {
        vm.Autores = (await _autores.GetAllAsync())
            .OrderBy(a => a.Nombre)
            .Select(a => new SelectListItem(a.Nombre, a.Id.ToString()))
            .ToList();
        vm.Categorias = (await _categorias.GetAllAsync())
            .OrderBy(c => c.Nombre)
            .Select(c => new SelectListItem(c.Nombre, c.Id.ToString()))
            .ToList();
    }

    // Validación del lado del servidor: el ISBN no se puede repetir
    private async Task ValidarIsbnDuplicado(LibroFormViewModel vm)
    {
        if (string.IsNullOrWhiteSpace(vm.Isbn)) return;
        var repetidos = await _libros.FindAsync(l => l.Isbn == vm.Isbn && l.Id != vm.Id);
        if (repetidos.Any())
            ModelState.AddModelError(nameof(LibroFormViewModel.Isbn), "Ya existe un libro registrado con ese ISBN");
    }

    [HttpGet, AllowAnonymous]   // catálogo visible para todos
    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Busqueda = q;
        var libros = await _libros.BuscarAsync(q);
        return View(libros.Select(l => l.ToLista()).ToList());
    }

    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _libros.GetDetalleAsync(id.Value);
        if (libro == null) return NotFound();
        return View(libro.ToDetalle());
    }

    [Authorize(Roles = "Admin")]   // solo el Administrador
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var vm = new LibroFormViewModel();
        await CargarListas(vm);
        return View(vm);
    }

    // El controlador recibe el ViewModel (no la entidad) y valida con ModelState
    [Authorize(Roles = "Admin")]   // solo el Administrador
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LibroFormViewModel vm)
    {
        await ValidarIsbnDuplicado(vm);

        if (!ModelState.IsValid)
        {
            await CargarListas(vm);
            return View(vm);
        }

        await _libros.AddAsync(vm.ToEntity());
        TempData["Exito"] = $"El libro \"{vm.Titulo}\" se registró correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]   // solo el Administrador
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _libros.GetByIdAsync(id.Value);
        if (libro == null) return NotFound();

        var vm = libro.ToForm();
        await CargarListas(vm);
        return View(vm);
    }

    [Authorize(Roles = "Admin")]   // solo el Administrador
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LibroFormViewModel vm)
    {
        if (id != vm.Id) return NotFound();

        await ValidarIsbnDuplicado(vm);

        if (!ModelState.IsValid)
        {
            await CargarListas(vm);
            return View(vm);
        }

        var libro = await _libros.GetByIdAsync(id);
        if (libro == null) return NotFound();

        vm.ApplyTo(libro);   // solo se copian los campos permitidos
        await _libros.UpdateAsync(libro);
        TempData["Exito"] = $"El libro \"{libro.Titulo}\" se actualizó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]   // solo el Administrador
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _libros.GetDetalleAsync(id.Value);
        if (libro == null) return NotFound();
        return View(libro.ToDetalle());
    }

    [Authorize(Roles = "Admin")]   // solo el Administrador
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
