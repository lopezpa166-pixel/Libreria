using Libreria.Interfaces;
using Libreria.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.Controllers;

public class PromocionesController : Controller
{
    private readonly ILibroRepository _libros;

    public PromocionesController(ILibroRepository libros) => _libros = libros;

    // Ruta amigable (SEO): /promociones-del-mes
    [Route("promociones-del-mes")]
    public async Task<IActionResult> Index()
    {
        var ofertas = await _libros.GetMasBaratosAsync(6);
        return View(ofertas.Select(l => l.ToLista()).ToList());
    }
}
