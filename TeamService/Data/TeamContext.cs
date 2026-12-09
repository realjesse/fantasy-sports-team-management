using Microsoft.EntityFrameworkCore;
using TeamService.Model;

namespace TeamService.Data
{
    public class TeamContext : DbContext
    {
        public TeamContext(DbContextOptions<TeamContext> options) : base(options)
        {
            //empty
        }

        public DbSet<Team> Teams { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("team");

            //seed data
            modelBuilder.Entity<Team>().HasData(
                new Team
                {
                    TeamId = 1,
                    TeamName = "Best Team"
                },
                new Team
                {
                    TeamId = 2,
                    TeamName = "Next Best Team"
                });
        }
    }
}
