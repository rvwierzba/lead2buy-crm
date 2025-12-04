using System;

namespace Lead2Buy.API.Models
{
    public class UserPreferences
    {
        public string UserId { get; set; } = default!;
        public List<string> ActiveWidgets { get; set; } = new();
    }
}