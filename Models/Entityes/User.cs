using Microsoft.AspNetCore.Identity;

namespace Auth.Models.Entityes
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Login { get; set; }
        public string Password { get; set; }

        public int RoleId { get; set; }  // Внешний ключ
        public Role Role { get; set; }   // Навигационное свойство

    }
}
