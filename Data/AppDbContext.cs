
using Microsoft.EntityFrameworkCore;
using ProjectTaskAPI.Models;

namespace ProjectTaskAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectTask> ProjectTasks { get; set; }
        public DbSet<CacheVersion> CacheVersions { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<CacheVersion>()
                .HasData(new CacheVersion
                {
                    Id = 1,
                    Version = 1
                });
        }

        public async Task<int> SaveWithCacheVersionAsync()
        {
            await using var transaction =
                await Database.BeginTransactionAsync();

            var result = await SaveChangesAsync();

            await CacheVersions
                .Where(c => c.Id == 1)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(c => c.Version,
                        c => c.Version + 1));

            await transaction.CommitAsync();

            return result;
        }
    }
}
