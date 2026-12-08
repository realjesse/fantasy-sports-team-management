using Microsoft.AspNetCore.Mvc;
using PlayerService.Models;

namespace PlayerService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PlayersController : Controller
    {
        // Private list of player here to store players
        private static List<Player> players = new List<Player>();


        //
        // =============================== THE ACTIONS ================================
        //

        // get all players
        [HttpGet]
        public ActionResult<List<Player>> GetPlayers()
        {
            return Ok(players);
        }

        // ADD a new player to the general pool
        [HttpPost]
        public ActionResult AddPlayer(Player player)
        {
            player.Id = players.Count + 1;
            player.IsDrafted = false;
            player.TeamId = null;
            players.Add(player);
            return Ok("Player added successfully!");
        }

        // ADD a player to a fantasy team
        [HttpPut("{id}/draft")]
        public ActionResult DraftPlayer(int id, int teamId)
        {
            var player = players.FirstOrDefault(p => p.Id == id);

            if (player == null)
            {
                return NotFound("Player not found!");
            }

            if (player.IsDrafted == true)
            {
                return BadRequest("Player is already drafted!");
            }

            player.IsDrafted = true;
            player.TeamId = teamId;
            return Ok("Player drafted successfully!");
        }

        // release a player from a fantasy team
        [HttpPut("{id}/release")]
        public ActionResult ReleasePlayer(int id)
        {
            var player = players.FirstOrDefault(p => p.Id == id);

            if (player == null)
            {
                return NotFound("Player not found!");
            }

            if (player.IsDrafted == false)
            {
                return BadRequest("Player is not drafted!");
            }

            player.IsDrafted = false;
            player.TeamId = null;
            return Ok("Player released successfully!");
        }

        // delete a player from the general pool
        [HttpDelete("{id}")]
        public ActionResult DeletePlayer(int id)
        {
            var player = players.FirstOrDefault(p => p.Id == id);

            if (player == null)
            {
                return NotFound("Player not found!");
            }

            players.Remove(player);
            return Ok("Player removed successfully!");
        }
    }
}