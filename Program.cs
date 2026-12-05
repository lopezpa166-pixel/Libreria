using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Libreria.Data;
using Libreria.Middleware;
using Libreria.Models;
using Microsoft.EntityFrameworkCore;

// Cultura fija para que los precios con punto decimal (120.50) se lean bien en los formularios
var culture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Conexion")));

var app = builder.Build();

// Middleware de rendimiento: PRIMERO, para medir todo el pipeline
app.UseMiddleware<RequestTimingMiddleware>();

// Crea la base de datos y las tablas si no existen, y carga datos de ejemplo
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        db.Database.EnsureCreated();

        if (!db.Libros.Any())
        {
            var novela = new Categoria { Nombre = "Novela" };
            var ciencia = new Categoria { Nombre = "Ciencia" };
            var infantil = new Categoria { Nombre = "Infantil" };
            var gm = new Autor { Nombre = "Gabriel García Márquez", Nacionalidad = "Colombia" };
            var cs = new Autor { Nombre = "Carl Sagan", Nacionalidad = "Estados Unidos" };
            var ase = new Autor { Nombre = "Antoine de Saint-Exupéry", Nacionalidad = "Francia" };

            db.Libros.AddRange(
                new Libro { Titulo = "Cien años de soledad", Isbn = "9780307474728", Precio = 120.50m, Stock = 15, StockMinimo = 5, Autor = gm, Categoria = novela },
                new Libro { Titulo = "El amor en los tiempos del cólera", Isbn = "9780307389732", Precio = 98.00m, Stock = 8, StockMinimo = 5, Autor = gm, Categoria = novela },
                new Libro { Titulo = "Cosmos", Isbn = "9780345539434", Precio = 145.00m, Stock = 4, StockMinimo = 5, Autor = cs, Categoria = ciencia },
                new Libro { Titulo = "Contacto", Isbn = "9781501197024", Precio = 110.00m, Stock = 10, StockMinimo = 5, Autor = cs, Categoria = ciencia },
                new Libro { Titulo = "El Principito", Isbn = "9780156012195", Precio = 60.00m, Stock = 25, StockMinimo = 8, Autor = ase, Categoria = infantil });
            db.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("ERROR de base de datos: " + ex.Message);
        Console.WriteLine("Revisa que PostgreSQL esté encendido y que la contraseña en appsettings.json sea correcta.");
        throw;
    }
}

app.UseRouting();

// Sitemap dinámico para SEO
app.MapGet("/sitemap.xml", async (HttpContext http, AppDbContext db) =>
{
    var baseUrl = $"{http.Request.Scheme}://{http.Request.Host}";
    XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

    var libros = await db.Libros.AsNoTracking().ToListAsync();

    var urlset = new XElement(ns + "urlset",
        new XElement(ns + "url",
            new XElement(ns + "loc", baseUrl + "/"),
            new XElement(ns + "priority", "1.0")),
        new XElement(ns + "url",
            new XElement(ns + "loc", baseUrl + "/promociones-del-mes"),
            new XElement(ns + "priority", "0.9")),
        libros.Select(l => new XElement(ns + "url",
            new XElement(ns + "loc", $"{baseUrl}/Libros/Details/{l.Id}"),
            new XElement(ns + "changefreq", "weekly"))));

    var xml = new XDocument(new XDeclaration("1.0", "utf-8", null), urlset);
    return Results.Content(xml.Declaration + Environment.NewLine + xml, "application/xml", Encoding.UTF8);
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
