using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.Companies;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services.Implementations
{
    public class CompanyService : ICompanyService
    {
        private readonly AppDbContext _db;

        public CompanyService(AppDbContext db)
        {
            _db = db;
        }

        // ============================================================
        // CRIA OU RECUPERA EMPRESA (case-insensitive)
        // ============================================================
        public async Task<Company> GetOrCreateByNameAsync(string companyName, string emailFromUser)
        {
            if (string.IsNullOrWhiteSpace(companyName))
                throw new Exception("O nome da empresa é obrigatório.");

            var normalized = companyName.Trim().ToLowerInvariant();

            // Verifica se já existe empresa com esse nome normalizado
            var company = await _db.Companies
                .FirstOrDefaultAsync(c => c.NormalizedName == normalized);

            if (company != null)
                return company;

            // Cria nova empresa
            company = new Company
            {
                Name = companyName.Trim(),
                NormalizedName = normalized,
                Email = emailFromUser,
                Phone = "",
                Cep = null,
                Street = null,
                Number = null,
                Neighborhood = null,
                City = null,
                State = null
            };

            _db.Companies.Add(company);
            await _db.SaveChangesAsync();

            return company;
        }

        // ============================================================
        // OBTÉM EMPRESA DO USUÁRIO LOGADO
        // ============================================================
        public async Task<CompanyDto?> GetByUserIdAsync(Guid userId)
        {
            var user = await _db.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new Exception("Usuário não encontrado.");

            if (user.Company == null)
                throw new Exception("Usuário não está vinculado a nenhuma empresa.");

            var c = user.Company;

            return new CompanyDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Cep = c.Cep,
                Street = c.Street,
                Number = c.Number,
                Neighborhood = c.Neighborhood,
                City = c.City,
                State = c.State
            };
        }

        // ============================================================
        // ATUALIZA EMPRESA DO USUÁRIO LOGADO
        // ============================================================
        public async Task UpdateByUserIdAsync(Guid userId, UpdateCompanyDto dto)
        {
            var user = await _db.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new Exception("Usuário não encontrado.");

            if (user.Company == null)
                throw new Exception("Usuário não está vinculado a nenhuma empresa.");

            var company = user.Company;

            // Normaliza o nome para verificar duplicação
            var newNormalizedName = dto.Name.Trim().ToLowerInvariant();

            // Verifica se já existe outra empresa com esse nome
            var existingCompany = await _db.Companies
                .FirstOrDefaultAsync(c =>
                    c.NormalizedName == newNormalizedName &&
                    c.Id != company.Id);

            if (existingCompany != null)
                throw new Exception("Já existe outra empresa com esse nome.");

            // Atualiza os dados
            company.Name = dto.Name.Trim();
            company.NormalizedName = newNormalizedName;
            company.Email = dto.Email.Trim();
            company.Phone = dto.Phone.Trim();
            company.Cep = dto.Cep;
            company.Street = dto.Street;
            company.Number = dto.Number;
            company.Neighborhood = dto.Neighborhood;
            company.City = dto.City;
            company.State = dto.State;
            company.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
        }
    }
}
