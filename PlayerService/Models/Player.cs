namespace PlayerService.Models
{
    public class Player
    {
        public int Id { get; set; }                   // Player's Id
        public string Name { get; set; }              // Player's name
        public string Position { get; set; }          // quarterback, front, or something, idk... i don't watch football :/
        public string TeamName { get; set; }          // Team name
        public bool IsDrafted { get; set; }           // draft status
        public int? TeamId { get; set; }       // which fantasy team has them (null if free)
    }
}
