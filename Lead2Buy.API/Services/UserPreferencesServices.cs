using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.User;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services;


public class UserPreferencesService : IUserPreferencesService
{
    private readonly AppDbContext _db;

    public UserPreferencesService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<UserPreferencesDto?> GetAsync(string userId)
    {
        var entity = await _db.UserPreferences
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId);

        return entity is null
            ? null
            : new UserPreferencesDto
            {
                UserId = entity.UserId,
                ActiveWidgets = entity.ActiveWidgets
            };
    }

    public async Task SaveAsync(UserPreferencesDto dto)
    {
        var entity = await _db.UserPreferences
            .FirstOrDefaultAsync(x => x.UserId == dto.UserId);

        if (entity is null)
        {
            entity = new UserPreferences
            {
                UserId = dto.UserId,
                ActiveWidgets = dto.ActiveWidgets
            };
            _db.UserPreferences.Add(entity);
        }
        else
        {
            entity.ActiveWidgets = dto.ActiveWidgets;
            _db.UserPreferences.Update(entity);
        }

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(string userId)
    {
        var entity = await _db.UserPreferences
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (entity is not null)
        {
            _db.UserPreferences.Remove(entity);
            await _db.SaveChangesAsync();
        }
    }
}
