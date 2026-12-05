using Libreria.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Controllers;

public class PromocionesController : Controller
{
    private readonly AppDbContext _db;
    public PromocionesController(AppDbContext db) => _db = db;

    // Ruta amigable (SEO): /promociones-del-mes
    [Route("promociones-del-mes")]
    public async Task<IActionResult> Index()
    {
        var ofertas = await _db.Libros.Include(l => l.Autor)
            .OrderBy(l => l.Precio).Take(6).ToListAsync();
        return View(ofertas);
    }
}
