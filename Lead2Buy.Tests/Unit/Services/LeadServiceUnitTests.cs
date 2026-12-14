using FluentAssertions;
using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.Enums;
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
            result.Status.Should().Be(LeadStatus.Novo);
        }

        [Fact]
        public async Task Should_Convert_Lead_To_Venda_Without_Duplicating_ConvertedClient()
        {
            var db = CreateInMemoryDb();
            var service = new LeadService(db);

            var created = await service.CreateAsync(new LeadCreateDto
            {
                Name = "Lead Venda",
                Phone = "11999999999",
                Email = "venda@empresa.com"
            });

            // Move to Venda
            await service.UpdateAsync(created.Id, new LeadUpdateDto
            {
                Name = created.Name,
                Phone = created.Phone,
                Email = created.Email,
                Status = LeadStatus.Venda
            });

            // Move back to FollowUp and again to Venda
            await service.UpdateAsync(created.Id, new LeadUpdateDto
            {
                Name = created.Name,
                Phone = created.Phone,
                Email = created.Email,
                Status = LeadStatus.FollowUp
            });

            await service.UpdateAsync(created.Id, new LeadUpdateDto
            {
                Name = created.Name,
                Phone = created.Phone,
                Email = created.Email,
                Status = LeadStatus.Venda
            });

            var convertedCount = await db.ConvertedClients.CountAsync(c => c.LeadId == created.Id);
            convertedCount.Should().Be(1);
        }

        [Fact]
        public async Task Should_Filter_Leads_By_Search_And_Status()
        {
            var db = CreateInMemoryDb();
            var service = new LeadService(db);

            await service.CreateAsync(new LeadCreateDto { Name = "Ana Alpha", Phone = "111", Status = LeadStatus.Novo });
            await service.CreateAsync(new LeadCreateDto { Name = "Bruno Beta", Phone = "222", Status = LeadStatus.Oportunidade });

            var filtered = await service.GetAllAsync(status: LeadStatus.Oportunidade, search: "bruno");

            filtered.Should().HaveCount(1);
            filtered[0].Name.Should().Be("Bruno Beta");
        }
    }
}
