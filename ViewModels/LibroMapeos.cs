using Libreria.Models;

namespace Libreria.ViewModels;

/// <summary>
/// Conversión controlada entre la entidad Libro y sus ViewModels.
/// Solo se copian los campos permitidos, nunca se enlaza la entidad directamente.
/// </summary>
public static class LibroMapeos
{
    public static LibroListaViewModel ToLista(this Libro l) => new()
    {
        Id = l.Id,
        Titulo = l.Titulo,
        Autor = l.Autor?.Nombre ?? string.Empty,
        Categoria = l.Categoria?.Nombre ?? string.Empty,
        Precio = l.Precio,
        Stock = l.Stock,
        StockBajo = l.Stock <= l.StockMinimo
    };

    public static LibroDetalleViewModel ToDetalle(this Libro l) => new()
    {
        Id = l.Id,
        Titulo = l.Titulo,
        Isbn = l.Isbn,
        Precio = l.Precio,
        Stock = l.Stock,
        StockMinimo = l.StockMinimo,
        Autor = l.Autor?.Nombre ?? string.Empty,
        Categoria = l.Categoria?.Nombre ?? string.Empty,
        Editorial = l.Editorial?.Nombre
    };

    public static LibroFormViewModel ToForm(this Libro l) => new()
    {
        Id = l.Id,
        Titulo = l.Titulo,
        Isbn = l.Isbn,
        Precio = l.Precio,
        Stock = l.Stock,
        StockMinimo = l.StockMinimo,
        AutorId = l.AutorId,
        CategoriaId = l.CategoriaId
    };

    public static Libro ToEntity(this LibroFormViewModel vm)
    {
        var libro = new Libro();
        vm.ApplyTo(libro);
        return libro;
    }

    public static void ApplyTo(this LibroFormViewModel vm, Libro libro)
    {
        libro.Titulo = vm.Titulo.Trim();
        libro.Isbn = string.IsNullOrWhiteSpace(vm.Isbn) ? null : vm.Isbn.Trim();
        libro.Precio = vm.Precio;
        libro.Stock = vm.Stock;
        libro.StockMinimo = vm.StockMinimo;
        libro.AutorId = vm.AutorId;
        libro.CategoriaId = vm.CategoriaId;
    }
}
