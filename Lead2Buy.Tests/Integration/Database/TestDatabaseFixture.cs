using Lead2Buy.API.Data;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;

namespace Lead2Buy.Tests.Integration.Database
{
    public class TestDatabaseFixture : IAsyncLifetime
    {
        public PostgreSqlContainer Container { get; private set; } = null!;
        public AppDbContext DbContext { get; private set; } = null!;

        public async Task InitializeAsync()
        {
            // Cria o container PostgreSQL usando a API nova do Testcontainers 4.x
            Container = new PostgreSqlBuilder()
                .WithDatabase("lead2buy_test")
                .WithUsername("postgres")
                .WithPassword("postgres")
                .WithImage("postgres:17")
                .Build();

            await Container.StartAsync();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(Container.GetConnectionString())
                .Options;

            DbContext = new AppDbContext(options);

            await DbContext.Database.MigrateAsync();
        }

        public async Task DisposeAsync()
        {
            await Container.StopAsync();
        }
    }
}
