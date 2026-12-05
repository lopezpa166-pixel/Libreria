namespace Libreria.Models;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public List<Libro> Libros { get; set; } = new();
}
