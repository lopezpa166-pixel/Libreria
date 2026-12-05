using Libreria.Models;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Autor> Autores => Set<Autor>();
    public DbSet<Libro> Libros => Set<Libro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // No permite borrar una categoría o autor que tenga libros
        modelBuilder.Entity<Libro>().HasOne(l => l.Autor).WithMany(a => a.Libros)
            .HasForeignKey(l => l.AutorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Libro>().HasOne(l => l.Categoria).WithMany(c => c.Libros)
            .HasForeignKey(l => l.CategoriaId).OnDelete(DeleteBehavior.Restrict);
    }
}
