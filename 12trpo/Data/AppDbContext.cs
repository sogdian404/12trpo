using Microsoft.EntityFrameworkCore;

namespace _12trpo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS; Database=12trpo; User ID=adm;Password=1234; TrustServerCertificate=True;");
        }
    }
}