using Microsoft.EntityFrameworkCore;
using PerformanceService.Model;

namespace PerformanceService.Data
{
    public class PerformanceContext(DbContextOptions<PerformanceContext> options) : DbContext(options)
    {
        internal const string Schema = "performance";

        public DbSet<PlayerPerformance> PlayerPerformances => Set<PlayerPerformance>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema(Schema);
        }
    }
}
