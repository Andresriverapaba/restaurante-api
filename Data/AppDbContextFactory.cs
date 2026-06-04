using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace RestauranteElegant.Api.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // Intenta cargar el appsettings.json de la API
            string basePath = Directory.GetCurrentDirectory();
            string jsonPath = Path.Combine(basePath, "appsettings.json");

            if (!File.Exists(jsonPath))
            {
                // Si se ejecuta desde otro directorio, sube un nivel
                jsonPath = Path.Combine(basePath, "RestauranteElegant.Api", "appsettings.json");
            }

            var config = new ConfigurationBuilder()
                .SetBasePath(Path.GetDirectoryName(jsonPath)!)
                .AddJsonFile(Path.GetFileName(jsonPath), optional: false, reloadOnChange: true)
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
