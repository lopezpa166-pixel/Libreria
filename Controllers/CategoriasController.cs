using Libreria.Interfaces;
using Libreria.Models;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.Controllers;

public class CategoriasController : Controller
{
    private readonly IRepository<Categoria> _repo;

    public CategoriasController(IRepository<Categoria> repo) => _repo = repo;

    public async Task<IActionResult> Index() =>
        View((await _repo.GetAllAsync()).OrderBy(x => x.Nombre).ToList());

    public IActionResult Create() => View(new Categoria());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombre")] Categoria model)
    {
        if (!ModelState.IsValid) return View(model);
        await _repo.AddAsync(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var model = await _repo.GetByIdAsync(id.Value);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre")] Categoria model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);
        await _repo.UpdateAsync(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var model = await _repo.GetByIdAsync(id.Value);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _repo.GetByIdAsync(id);
        if (model != null && !await _repo.DeleteAsync(model))
            TempData["Error"] = "No se puede eliminar: tiene libros asociados.";
        return RedirectToAction(nameof(Index));
    }
}
