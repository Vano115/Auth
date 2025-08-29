using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Auth.Models.Entityes;
using YamlDotNet.Core.Tokens;
using static System.Net.Mime.MediaTypeNames;

namespace Auth.Models.Db.Context
{
    public class AuthContext : DbContext
    {
        // Объекты таблицы Users
        public DbSet<User> Users { get; set; }

        // Объекты таблицы Users
        public DbSet<Role> Roles { get; set; }

        public AuthContext(DbContextOptions<AuthContext> options) : base(options)
        {
            Database.EnsureCreated();
            //Database.EnsureDeleted();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>()
              .HasIndex(x => x.Name)
              .IsUnique();
        }
    }
}
