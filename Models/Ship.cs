
namespace UBS.Models
{
    public class Ship
    {
        public int ShipId { get; set; }
        public int PlayerId { get; set; }
        public int ShipTypeId { get; set; }
        public bool Sunk { get; set; } = false;
    }
}
