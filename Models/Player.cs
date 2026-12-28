namespace UBS.Models

{
    using System.ComponentModel.DataAnnotations;
    public class Player
    {
        public int PlayerId { get; set; }
        public int GameId { get; set; }
        public int UserId { get; set; }
       
        [Range (1, 2)]
        public int Seat { get; set; }
        [Range (1,6)]
        public int? DiceRoll { get; set; }
    }
}
