namespace Lead2Buy.API.DTOs.Users
{
    public class UpdateUserDto
    {
        public string FullName { get; set; } = null!;
        public string Role { get; set; } = null!;
        public bool isActive { get; set; }
    }
}
