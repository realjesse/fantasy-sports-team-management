using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerformanceService.Data;
using PerformanceService.Model;

namespace PerformanceService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceController(PerformanceContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlayerPerformance>>> Get()
        {
            return await context.PlayerPerformances.AsNoTracking()
                .OrderBy(performance => performance.PlayerId)
                .ToListAsync();
        }

        [HttpGet("{playerId:int}")]
        public async Task<ActionResult<PlayerPerformance>> GetByPlayerId(int playerId)
        {
            var performance = await context.PlayerPerformances.AsNoTracking()
                .SingleOrDefaultAsync(performance => performance.PlayerId == playerId);
            if (performance is null)
            {
                return NotFound();
            }

            return performance;
        }

        [HttpPost("{playerId:int}/simulate")]
        public async Task<ActionResult<PlayerPerformance>> Simulate(int playerId)
        {
            if (playerId <= 0)
            {
                return BadRequest("Player ID must be positive.");
            }

            var yards = Random.Shared.Next(0, 151);
            var touchdowns = Random.Shared.Next(0, 4);

            await using var transaction = await context.Database.BeginTransactionAsync();
            // Lock the player row or missing key until the insert or update commits.
            var performance = await context.PlayerPerformances
                .FromSql($"""
                    SELECT [PlayerId], [GamesPlayed], [Yards], [Touchdowns]
                    FROM [performance].[PlayerPerformances] WITH (UPDLOCK, HOLDLOCK)
                    WHERE [PlayerId] = {playerId}
                    """)
                .SingleOrDefaultAsync();

            if (performance is null)
            {
                performance = new PlayerPerformance { PlayerId = playerId };
                context.PlayerPerformances.Add(performance);
            }

            performance.GamesPlayed++;
            performance.Yards += yards;
            performance.Touchdowns += touchdowns;

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return performance;
        }
    }
}
