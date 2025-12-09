using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;

namespace Lead2Buy.API.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Lê a mesma connection string usada em runtime (docker-compose injeta do .env)
            var conn = Environment.GetEnvironmentVariable("DB_CONNECTION");
            if (string.IsNullOrWhiteSpace(conn))
            {
                // Fallback alinhado ao .env que você mostrou
                conn = "Host=lead2buy-db;Port=5432;Database=lead2buy_db;Username=postgres;Password=@RVWSecretLeadsData";
            }

            optionsBuilder.UseNpgsql(conn);
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
