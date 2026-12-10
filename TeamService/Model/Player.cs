namespace TeamService.Model
{
    //mirrors Player service's player model 
    //used as a DTO and not stored in this microservice's database
    public class Player
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public bool IsDrafted { get; set; }
        public int? TeamId { get; set; }
    }
}
