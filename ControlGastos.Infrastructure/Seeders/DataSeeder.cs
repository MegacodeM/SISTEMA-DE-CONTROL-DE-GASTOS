using ControlGastos.Domain.Entities;
using ControlGastos.Domain.Enums;
using ControlGastos.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ControlGastos.Infrastructure.Seeders;

public static class DataSeeder
{
    public static async Task SeedAsync(GastosDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await context.Database.MigrateAsync();

        // Roles
        string[] roles = ["Admin", "Usuario"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Usuario demo
        const string demoEmail = "demo@controlgastos.com";
        var demoUser = await userManager.FindByEmailAsync(demoEmail);
        if (demoUser == null)
        {
            demoUser = new ApplicationUser
            {
                UserName = demoEmail,
                Email = demoEmail,
                NombreCompleto = "Usuario Demo",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(demoUser, "Demo@123456");
            await userManager.AddToRoleAsync(demoUser, "Usuario");
        }

        // Categorías por defecto
        if (!await context.Categorias.AnyAsync())
        {
            var categorias = new List<Categoria>
            {
                new() { Nombre = "Sueldo", Tipo = TipoCategoria.Ingreso, UsuarioId = demoUser.Id },
                new() { Nombre = "Freelance", Tipo = TipoCategoria.Ingreso, UsuarioId = demoUser.Id },
                new() { Nombre = "Inversiones", Tipo = TipoCategoria.Ingreso, UsuarioId = demoUser.Id },
                new() { Nombre = "Comida", Tipo = TipoCategoria.Gasto, UsuarioId = demoUser.Id },
                new() { Nombre = "Transporte", Tipo = TipoCategoria.Gasto, UsuarioId = demoUser.Id },
                new() { Nombre = "Salud", Tipo = TipoCategoria.Gasto, UsuarioId = demoUser.Id },
                new() { Nombre = "Entretenimiento", Tipo = TipoCategoria.Gasto, UsuarioId = demoUser.Id },
                new() { Nombre = "Servicios", Tipo = TipoCategoria.Gasto, UsuarioId = demoUser.Id },
            };
            context.Categorias.AddRange(categorias);
            await context.SaveChangesAsync();
        }
    }
}
