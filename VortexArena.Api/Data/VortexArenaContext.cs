using Microsoft.EntityFrameworkCore;
using VortexArena.Api.Models;

namespace VortexArena.Api.Data
{
    public class VortexArenaContext : DbContext
    {
        public VortexArenaContext(DbContextOptions<VortexArenaContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
            });
        }
    }
}