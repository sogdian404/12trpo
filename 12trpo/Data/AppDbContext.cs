using Microsoft.EntityFrameworkCore;

namespace _12trpo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<InterestGroup> InterestGroups { get; set; }
        public DbSet<UserInterestGroup> UserInterestGroups { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS; Database=12trpo; User ID=adm;Password=1234; TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(u => u.UserProfile)
                .WithOne(us => us.User)
                .HasForeignKey<UserProfile>(up => up.Id);

            modelBuilder.Entity<Role>().ToTable("Roles")
                .HasMany(r => r.Users)
                .WithOne(u => u.Role)
                .HasForeignKey(u => u.RoleId);

            // cоставной первичный ключ
            modelBuilder.Entity<UserInterestGroup>()
                .HasKey(uig => new { uig.UserId, uig.InterestGroupId });

            // Связь с таблицей User
            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(uig => uig.User)
                .WithMany(u => u.UserInterestGroups)
                .HasForeignKey(uig => uig.UserId);

            // Связь с таблицей InterestGroup
            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(uig => uig.InterestGroup)
                .WithMany(ig => ig.UserInterestGroups)
                .HasForeignKey(uig => uig.InterestGroupId);

            // Ограничение уникальности названия группы
            modelBuilder.Entity<InterestGroup>()
                .HasIndex(ig => ig.Title)
                .IsUnique();
        }
        }
}