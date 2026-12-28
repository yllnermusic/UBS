namespace UBS.Models
{
    public class Game
    {
        public int GameId { get; set; }
        public string Status { get; set; } = "waiting";
        public int? CurrentTurnPlayerId { get; set; } 
        public int? WinnterPlayerId { get; set; }

    }
}
