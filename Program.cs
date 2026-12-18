using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Libreria.Data;
using Libreria.Interfaces;
using Libreria.Middleware;
using Libreria.Models;
using Libreria.Repositorios;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// Cultura fija para que los precios con punto decimal (120.50) se lean bien en los formularios
var culture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Conexion")));

// ASP.NET Core Identity: usuarios y roles guardados en PostgreSQL mediante AppDbContext
builder.Services.AddIdentity<IdentityUser, IdentityRole>(opt =>
    {
        opt.Password.RequiredLength = 8;
        opt.Password.RequireDigit = true;
        opt.Password.RequireUppercase = true;
        opt.Password.RequireLowercase = true;
        opt.Password.RequireNonAlphanumeric = true;
        opt.User.RequireUniqueEmail = true;
        opt.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddEntityFrameworkStores<AppDbContext>();

// A dónde se redirige al usuario sin sesión y al que no tiene el rol necesario
builder.Services.ConfigureApplicationCookie(opt =>
{
    opt.LoginPath = "/Account/Login";
    opt.AccessDeniedPath = "/Account/AccessDenied";
});

// Patrón Repository: los controladores piden interfaces y el contenedor entrega la implementación
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ILibroRepository, LibroRepository>();

var app = builder.Build();

// Seeding: crea los roles "Admin" y "Usuario" y las cuentas de prueba al arrancar
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
}

// Middleware de rendimiento: PRIMERO, para medir todo el pipeline
app.UseMiddleware<RequestTimingMiddleware>();

app.UseStaticFiles();   // sirve wwwroot (site.css)

app.UseRouting();

app.UseAuthentication();   // 1) ¿quién es? (lee la cookie de sesión)
app.UseAuthorization();    // 2) ¿qué puede hacer? ([Authorize] y roles)

// Sitemap dinámico para SEO
app.MapGet("/sitemap.xml", async (HttpContext http, IRepository<Libro> repo) =>
{
    var baseUrl = $"{http.Request.Scheme}://{http.Request.Host}";
    XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

    var libros = await repo.GetAllAsync();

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
