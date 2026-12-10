using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;
using PerformanceService.Model;

namespace PerformanceService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceController : ControllerBase
    {
        private static readonly ConcurrentDictionary<int, PlayerPerformance> Performances = new();

        [HttpGet]
        public ActionResult<IEnumerable<PlayerPerformance>> Get()
        {
            return Performances.Values.OrderBy(performance => performance.PlayerId).ToList();
        }

        [HttpGet("{playerId:int}")]
        public ActionResult<PlayerPerformance> GetByPlayerId(int playerId)
        {
            if (!Performances.TryGetValue(playerId, out var performance))
            {
                return NotFound();
            }

            return performance;
        }

        [HttpPost("{playerId:int}/simulate")]
        public ActionResult<PlayerPerformance> Simulate(int playerId)
        {
            if (playerId <= 0)
            {
                return BadRequest("Player ID must be positive.");
            }

            var yards = Random.Shared.Next(0, 151);
            var touchdowns = Random.Shared.Next(0, 4);

            return Performances.AddOrUpdate(
                playerId,
                new PlayerPerformance(playerId, 1, yards, touchdowns),
                (_, current) => current with
                {
                    GamesPlayed = current.GamesPlayed + 1,
                    Yards = current.Yards + yards,
                    Touchdowns = current.Touchdowns + touchdowns
                });
        }
    }
}
