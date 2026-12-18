using Libreria.Interfaces;
using Libreria.Models;
using Libreria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.Controllers;

[Authorize(Roles = "Admin")]   // todo el controlador es solo para el Administrador
public class AutoresController : Controller
{
    private readonly IRepository<Autor> _repo;

    public AutoresController(IRepository<Autor> repo) => _repo = repo;

    private static AutorViewModel ToVm(Autor x) => new() { Id = x.Id, Nombre = x.Nombre, Nacionalidad = x.Nacionalidad };

    [HttpGet]
    public async Task<IActionResult> Index() =>
        View((await _repo.GetAllAsync()).OrderBy(x => x.Nombre).Select(ToVm).ToList());

    [HttpGet]
    public IActionResult Create() => View(new AutorViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AutorViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        await _repo.AddAsync(new Autor { Nombre = vm.Nombre, Nacionalidad = vm.Nacionalidad });
        TempData["Exito"] = "Autor registrado correctamente.";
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
    public async Task<IActionResult> Edit(int id, AutorViewModel vm)
    {
        if (id != vm.Id) return NotFound();
        if (!ModelState.IsValid) return View(vm);

        var entidad = await _repo.GetByIdAsync(id);
        if (entidad == null) return NotFound();

        entidad.Nombre = vm.Nombre;
        entidad.Nacionalidad = vm.Nacionalidad;
        await _repo.UpdateAsync(entidad);
        TempData["Exito"] = "Autor actualizado correctamente.";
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
                TempData["Exito"] = "Autor eliminado correctamente.";
            else
                TempData["Error"] = "No se puede eliminar: tiene libros asociados.";
        }
        return RedirectToAction(nameof(Index));
    }
}
