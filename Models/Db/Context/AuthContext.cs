using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Auth.Models.Entityes;
using YamlDotNet.Core.Tokens;

namespace Auth.Models.Db.Context
{
    public class AuthContext : DbContext
    {
        // Объекты таблицы Users
        public DbSet<User> Users { get; set; }

        public AuthContext(DbContextOptions<AuthContext> options) : base(options)
        {
            Database.EnsureDeleted();
        }
    }
}
