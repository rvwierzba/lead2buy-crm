namespace Lead2Buy.API.DTOs.User
{
    public class AuthUserDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
    }
}
