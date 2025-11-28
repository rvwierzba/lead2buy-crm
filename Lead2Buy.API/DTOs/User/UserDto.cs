namespace Lead2Buy.API.Dtos.User
{
    /// <summary>
    /// Representa um usuário do sistema.
    /// </summary>
    public class UserDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
    }


}
