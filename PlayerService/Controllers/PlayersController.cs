using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlayerService.Models;     // for Player class access
using PlayerService;            // for AppDbContext access

namespace PlayerService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PlayersController : Controller
    {

        // NOTE:
        //     statis List here vs AppDbContext (let us talks to the actual sql server) 
        // 
        // Private list of player here to store players (script wrote in index send POST request to /players here, then it adds the player to the static C# list, and GET return this list... dont use this on actual db
        //private static List<Player> players = new List<Player>(); // dont use it


        // Actual AppDbContext info
        private readonly AppDbContext _context;

        public PlayersController(AppDbContext context)
        {
            _context = context;
        }

        //
        // =============================== THE ACTIONS ================================
        //

        // get all players
        [HttpGet]
        public async Task<ActionResult<List<Player>>> GetPlayers()
        {
            return await _context.Players.ToListAsync();
        }


        // ADD a new player to the general pool
        [HttpPost]
        public async Task<ActionResult> AddPlayer(Player player)
        {
            player.IsDrafted = false;
            player.TeamId = null;
            _context.Players.Add(player);
            await _context.SaveChangesAsync();
            return Ok("Player added successfully!");
        }

        // ADD a player to a fantasy team
        [HttpPut("{id}/draft")]
        public async Task<ActionResult> DraftPlayer(int id, int teamId)
        {
            var player = await _context.Players.FirstOrDefaultAsync(p => p.Id == id);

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
            await _context.SaveChangesAsync();
            return Ok("Player drafted successfully!");
        }

        // release a player from a fantasy team
        [HttpPut("{id}/release")]
        public async Task<ActionResult> ReleasePlayer(int id)
        {
            var player = await _context.Players.FirstOrDefaultAsync(p => p.Id == id);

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
            await _context.SaveChangesAsync();
            return Ok("Player released successfully!");
        }

        // delete a player from the general pool
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePlayer(int id)
        {
            var player = await _context.Players.FirstOrDefaultAsync(p => p.Id == id);

            if (player == null)
            {
                return NotFound("Player not found!");
            }

            _context.Players.Remove(player);
            await _context.SaveChangesAsync();
            return Ok("Player removed successfully!");
        }
    }
}