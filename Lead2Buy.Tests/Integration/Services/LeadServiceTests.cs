using FluentAssertions;
using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.Services.Implementations;
using Lead2Buy.Tests.Integration;
using Lead2Buy.Tests.Integration.Database;

namespace Lead2Buy.Tests.Integration.Services
{
    public class LeadServiceTests : TestBase
    {
        public LeadServiceTests(TestDatabaseFixture fixture) : base(fixture) { }

        [Fact]
        public async Task Should_Create_Lead_Successfully()
        {
            var service = new LeadService(Fixture.DbContext);

            var dto = new LeadCreateDto
            {
                Name = "Rafael Teste",
                Phone = "11999999999",
                Email = "rafael@test.com"
            };

            var result = await service.CreateAsync(dto);

            result.Id.Should().NotBeEmpty();
            result.Name.Should().Be("Rafael Teste");
        }
    }
}
