using Lead2Buy.API.DTOs.Companies;
using Lead2Buy.API.Domain;
using System;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface ICompanyService
    {
        Task<Company> GetOrCreateByNameAsync(string companyName, string emailFromUser);
        Task<CompanyDto?> GetByUserIdAsync(Guid userId);
        Task UpdateByUserIdAsync(Guid userId, UpdateCompanyDto dto);
    }
}
