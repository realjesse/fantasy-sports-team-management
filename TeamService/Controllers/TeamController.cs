using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamService.Data;
using TeamService.Model;


namespace TeamService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamController : ControllerBase
    {
        private readonly TeamContext context;
        private static readonly HttpClient playerHttp = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        private readonly string playerUrl;

        //calling the player service for all players, returning null if service can't be reached
        //this allows team service to continue to run even if player service fails
        //used by get all and get one endpoints
        //this is necessary as Team model uses List of Player to display
        private async Task<List<Player>?> GetAllPlayersFromService()
        {
            try
            {
                return await playerHttp.GetFromJsonAsync<List<Player>>($"{playerUrl}/players");
            }
            catch (Exception ex) when (ex is HttpRequestException
            || ex is TaskCanceledException
            || ex is System.Text.Json.JsonException)
            {
                //player service is down, too slow, or data return is unexpected
                //team is still returned even if player service fails
                Console.WriteLine($"Player call failed: {ex.Message}");
                return null;
            }
        }

        public TeamController(TeamContext context, IConfiguration config)
        {
            this.context = context;

            //url coming from appsettings
            //in Azure App Service setting will override this with environment variable
            //PlayerService__BaseUrl
            playerUrl = config["PlayerService:BaseUrl"];
        }

        //listing all teams and their players
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Team>>> Get()
        {
            var teams = await context.Teams.ToListAsync();
            var players = await GetAllPlayersFromService();

            if (players != null)
            {
                foreach (var team in teams)
                {
                    team.Players = players.Where(p => p.TeamId == team.TeamId).ToList();
                }
            }

            return teams;
        }

        //team details plus players from Player Service
        [HttpGet("{id}")]
        public async Task<ActionResult<Team>> GetById(int id)
        {
            var team = await context.Teams.FindAsync(id);

            if (team == null)
            {
                return NotFound();
            }

            var players = await GetAllPlayersFromService();

            if (players != null)
            {
                team.Players = players?.Where(p => p.TeamId == id).ToList();
            }

            return team;
        }

        //create a team
        [HttpPost]
        public async Task<ActionResult<Team>> Create(Team newTeam)
        {
            if (string.IsNullOrWhiteSpace(newTeam.TeamName))
            {
                return BadRequest("Team name is required!");
            }

            var team = new Team { TeamName = newTeam.TeamName };
            context.Teams.Add(team);
            await context.SaveChangesAsync();

            //TeamId gets filled in by database 
            return CreatedAtAction(nameof(GetById), new { id = team.TeamId }, team);
        }


        //rename an existing team
        [HttpPut("{id}")]
        public async Task<ActionResult<Team>> Update(int id, Team updatedTeam)
        {
            var team = await context.Teams.FindAsync(id);
            if (team == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(updatedTeam.TeamName))
            {
                return BadRequest("Team name is required!");
            }

            team.TeamName = updatedTeam.TeamName;
            await context.SaveChangesAsync();

            return Ok(team);
        }

    }
}
