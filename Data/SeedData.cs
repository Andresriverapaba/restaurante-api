using RestauranteElegant.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace RestauranteElegant.Api.Data
{
    public static class SeedData
    {
        public static void EnsureSeed(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
                                              .CreateLogger("SeedData");

            db.Database.Migrate();

            // ============================
            // CREAR ADMIN SOLO SI NO EXISTE
            // ============================
            if (!db.Usuarios.Any(u => u.Rol == "Admin"))
            {
                var admin = new Usuario
                {
                    Nombre = "Admin",
                    Email = "admin@restaurante.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    Rol = "Admin"
                };

                db.Usuarios.Add(admin);
                logger.LogInformation("Admin creado correctamente.");
            }
            else
            {
                logger.LogInformation("Admin ya existe. No se insertó uno nuevo.");
            }

            // ============================
            // INSERTAR PLATOS SOLO SI LA TABLA ESTÁ VACÍA
            // ============================
            if (!db.Platos.Any())
            {
                db.Platos.AddRange(new[]
                {
                    new Plato { Nombre="Pizza Margarita", Descripcion="Tomate, mozzarella, albahaca", Precio=18000 },
                    new Plato { Nombre="Hamburguesa Clásica", Descripcion="Carne, queso, lechuga", Precio=15000 },
                    new Plato { Nombre="Lasaña Boloñesa", Descripcion="Capas de pasta y carne", Precio=22000 },
                    new Plato { Nombre="Ensalada César", Descripcion="Lechuga, pollo, aderezo César", Precio=12000 },
                    new Plato { Nombre="Pollo a la Brasa", Descripcion="Pollo marinado y asado", Precio=20000 },
                    new Plato { Nombre="Sushi Roll 8pz", Descripcion="Rolls surtidos", Precio=25000 },
                    new Plato { Nombre="Pasta Alfredo", Descripcion="Pasta con salsa cremosa", Precio=16000 },
                    new Plato { Nombre="Tacos (3)", Descripcion="Carne, cebolla, cilantro", Precio=14000 },
                    new Plato { Nombre="Wrap Vegetariano", Descripcion="Verduras y hummus", Precio=13000 },
                    new Plato { Nombre="Postre del Día", Descripcion="Dulce sorpresa", Precio=8000 }
                });

                logger.LogInformation("Platos insertados correctamente.");
            }
            else
            {
                logger.LogInformation("La tabla Platos ya tiene datos. No se insertaron nuevos.");
            }

            db.SaveChanges();

            logger.LogInformation("Migraciones y SeedData ejecutados correctamente.");
        }
    }
}
