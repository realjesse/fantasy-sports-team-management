using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeamService.Model
{
    public class Team
    {
        [Key]
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;

        //Players are owned by PlayerService and do not get stored in Teams table
        //TeamController requests them over REST and fills this property for the response
        //This microservice never touches the PlayerService's database table
        //
        [NotMapped] //tells EF to ignore thise property so no column or table is created and migration is unaffected
        public List<Player>? Players { get; set; }

    }
}
