using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PerformanceService.Model
{
    public class PlayerPerformance
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PlayerId { get; set; }

        public int GamesPlayed { get; set; }
        public int Yards { get; set; }
        public int Touchdowns { get; set; }
    }
}
