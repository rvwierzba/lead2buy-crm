using System;

namespace Lead2Buy.API.DTOs.User;

public class UserPreferencesDto
{
    public string UserId { get; set; } = default!;
    public List<string> ActiveWidgets { get; set; } = new();
}
