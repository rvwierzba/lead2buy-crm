using FluentAssertions;
using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.Tests.Unit.Services
{
    public class LeadServiceUnitTests
    {
        private AppDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task Should_Create_Lead_InMemory()
        {
            var db = CreateInMemoryDb();
            var service = new LeadService(db);

            var dto = new LeadCreateDto
            {
                Name = "Teste",
                Phone = "123",
                Email = "t@t.com"
            };

            var result = await service.CreateAsync(dto);

            result.Name.Should().Be("Teste");
        }
    }
}
