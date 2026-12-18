using Microsoft.AspNetCore.Identity;

namespace Libreria.Data;

/// <summary>
/// Seeding de Identity: crea los roles "Admin" y "Usuario" y dos cuentas de prueba
/// cada vez que arranca la aplicación (solo si todavía no existen).
/// </summary>
public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var usuarios = services.GetRequiredService<UserManager<IdentityUser>>();
        var config = services.GetRequiredService<IConfiguration>();

        // 1) Roles
        foreach (var rol in new[] { "Admin", "Usuario" })
        {
            if (!await roles.RoleExistsAsync(rol))
                await roles.CreateAsync(new IdentityRole(rol));
        }

        // 2) Cuentas de prueba (las contraseñas pueden cambiarse en la configuración: Seed:AdminPassword / Seed:UsuarioPassword)
        await CrearUsuarioAsync(usuarios, "admin@libreria.com",
            config["Seed:AdminPassword"] ?? "Admin#2026", "Admin");
        await CrearUsuarioAsync(usuarios, "usuario@libreria.com",
            config["Seed:UsuarioPassword"] ?? "Usuario#2026", "Usuario");
    }

    private static async Task CrearUsuarioAsync(UserManager<IdentityUser> usuarios, string email, string password, string rol)
    {
        var user = await usuarios.FindByEmailAsync(email);
        if (user == null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var resultado = await usuarios.CreateAsync(user, password);
            if (!resultado.Succeeded)
                throw new InvalidOperationException(
                    "No se pudo crear el usuario " + email + ": " + string.Join("; ", resultado.Errors.Select(e => e.Description)));
        }

        if (!await usuarios.IsInRoleAsync(user, rol))
            await usuarios.AddToRoleAsync(user, rol);
    }
}
