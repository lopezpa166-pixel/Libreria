using Libreria.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.Controllers;

public class PromocionesController : Controller
{
    private readonly ILibroRepository _libros;

    public PromocionesController(ILibroRepository libros) => _libros = libros;

    // Ruta amigable (SEO): /promociones-del-mes
    [Route("promociones-del-mes")]
    public async Task<IActionResult> Index() =>
        View((await _libros.GetMasBaratosAsync(6)).ToList());
}
