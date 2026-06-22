using Microsoft.AspNetCore.Identity;
using Semana4_Tarea1.Data;

namespace Semana4_Tarea1.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            if (await userManager.FindByEmailAsync("admin@almacenera.com") == null)
            {
                var user = new IdentityUser
                {
                    UserName = "admin@almacenera.com",
                    Email = "admin@almacenera.com",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, "Admin123!");

                if (result.Succeeded)
                {
                    Console.WriteLine("Usuario admin creado exitosamente");
                    Console.WriteLine("Email: admin@almacenera.com");
                    Console.WriteLine("Password: Admin123!");
                }
                else
                {
                    Console.WriteLine("Error creando usuario:");
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"   {error.Description}");
                    }
                }
            }
        }
    }
}