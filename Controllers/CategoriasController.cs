using Libreria.Interfaces;
using Libreria.Models;
using Libreria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.Controllers;

[Authorize(Roles = "Admin")]   // todo el controlador es solo para el Administrador
public class CategoriasController : Controller
{
    private readonly IRepository<Categoria> _repo;

    public CategoriasController(IRepository<Categoria> repo) => _repo = repo;

    private static CategoriaViewModel ToVm(Categoria x) => new() { Id = x.Id, Nombre = x.Nombre };

    [HttpGet]
    public async Task<IActionResult> Index() =>
        View((await _repo.GetAllAsync()).OrderBy(x => x.Nombre).Select(ToVm).ToList());

    [HttpGet]
    public IActionResult Create() => View(new CategoriaViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoriaViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        await _repo.AddAsync(new Categoria { Nombre = vm.Nombre });
        TempData["Exito"] = "Categoría registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var entidad = await _repo.GetByIdAsync(id.Value);
        if (entidad == null) return NotFound();
        return View(ToVm(entidad));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoriaViewModel vm)
    {
        if (id != vm.Id) return NotFound();
        if (!ModelState.IsValid) return View(vm);

        var entidad = await _repo.GetByIdAsync(id);
        if (entidad == null) return NotFound();

        entidad.Nombre = vm.Nombre;
        await _repo.UpdateAsync(entidad);
        TempData["Exito"] = "Categoría actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var entidad = await _repo.GetByIdAsync(id.Value);
        if (entidad == null) return NotFound();
        return View(ToVm(entidad));
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var entidad = await _repo.GetByIdAsync(id);
        if (entidad != null)
        {
            if (await _repo.DeleteAsync(entidad))
                TempData["Exito"] = "Categoría eliminado correctamente.";
            else
                TempData["Error"] = "No se puede eliminar: tiene libros asociados.";
        }
        return RedirectToAction(nameof(Index));
    }
}
