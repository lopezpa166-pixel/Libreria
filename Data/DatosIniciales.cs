using Libreria.Models;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Data;

public static class DatosIniciales
{
    public static void CargarDatosIniciales(this ModelBuilder mb)
    {
        mb.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Novela" },
            new Categoria { Id = 2, Nombre = "Ciencia" },
            new Categoria { Id = 3, Nombre = "Infantil" });

        mb.Entity<Autor>().HasData(
            new Autor { Id = 1, Nombre = "Gabriel García Márquez", Nacionalidad = "Colombia" },
            new Autor { Id = 2, Nombre = "Carl Sagan", Nacionalidad = "Estados Unidos" },
            new Autor { Id = 3, Nombre = "Antoine de Saint-Exupéry", Nacionalidad = "Francia" });

        mb.Entity<Editorial>().HasData(
            new Editorial { Id = 1, Nombre = "Alfaguara", Pais = "España" },
            new Editorial { Id = 2, Nombre = "Planeta", Pais = "España" },
            new Editorial { Id = 3, Nombre = "Salamandra", Pais = "España" });

        mb.Entity<Libro>().HasData(
            new Libro { Id = 1, Titulo = "Cien años de soledad", Isbn = "9780307474728", Precio = 120.50m, Stock = 15, StockMinimo = 5, AutorId = 1, CategoriaId = 1, EditorialId = 1 },
            new Libro { Id = 2, Titulo = "El amor en los tiempos del cólera", Isbn = "9780307389732", Precio = 98.00m, Stock = 8, StockMinimo = 5, AutorId = 1, CategoriaId = 1, EditorialId = 1 },
            new Libro { Id = 3, Titulo = "Cosmos", Isbn = "9780345539434", Precio = 145.00m, Stock = 4, StockMinimo = 5, AutorId = 2, CategoriaId = 2, EditorialId = 2 },
            new Libro { Id = 4, Titulo = "Contacto", Isbn = "9781501197024", Precio = 110.00m, Stock = 10, StockMinimo = 5, AutorId = 2, CategoriaId = 2, EditorialId = 2 },
            new Libro { Id = 5, Titulo = "El Principito", Isbn = "9780156012195", Precio = 60.00m, Stock = 25, StockMinimo = 8, AutorId = 3, CategoriaId = 3, EditorialId = 3 });

        mb.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nombre = "Cliente General", Ci = "0" });
    }
}
