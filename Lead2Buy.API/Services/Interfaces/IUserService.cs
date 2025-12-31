using Lead2Buy.API.DTOs.Users;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface IUserService
    {
       Task<List<UserListDto>> GetUsersByCompanyAsync(Guid companyId);
       Task UpdateUserAsync(Guid companyId, Guid userId, UpdateUserDto dto);
       

    }
}
