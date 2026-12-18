using Libreria.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Data;

// IdentityDbContext agrega las tablas de usuarios y roles (AspNetUsers, AspNetRoles, ...)
public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Autor> Autores => Set<Autor>();
    public DbSet<Editorial> Editoriales => Set<Editorial>();
    public DbSet<Libro> Libros => Set<Libro>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);   // OBLIGATORIO: configura las tablas de Identity

        // Precisión financiera (ODS 8): 10 dígitos en total, 2 decimales
        modelBuilder.Entity<Libro>().Property(l => l.Precio).HasPrecision(10, 2);
        modelBuilder.Entity<Venta>().Property(v => v.Total).HasPrecision(12, 2);
        modelBuilder.Entity<DetalleVenta>().Property(d => d.PrecioUnitario).HasPrecision(10, 2);

        // El ISBN no se puede repetir
        modelBuilder.Entity<Libro>().HasIndex(l => l.Isbn).IsUnique();

        // Relaciones: no se borra un autor, categoría, editorial, cliente o libro que esté en uso
        modelBuilder.Entity<Libro>().HasOne(l => l.Autor).WithMany(a => a.Libros)
            .HasForeignKey(l => l.AutorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Libro>().HasOne(l => l.Categoria).WithMany(c => c.Libros)
            .HasForeignKey(l => l.CategoriaId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Libro>().HasOne(l => l.Editorial).WithMany(e => e.Libros)
            .HasForeignKey(l => l.EditorialId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Venta>().HasOne(v => v.Cliente).WithMany(c => c.Ventas)
            .HasForeignKey(v => v.ClienteId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DetalleVenta>().HasOne(d => d.Libro).WithMany()
            .HasForeignKey(d => d.LibroId).OnDelete(DeleteBehavior.Restrict);
        // Si se borra una venta, se borran sus detalles (comportamiento por defecto)

        modelBuilder.CargarDatosIniciales();
    }
}
