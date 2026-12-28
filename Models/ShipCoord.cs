using System.ComponentModel.DataAnnotations;

namespace UBS.Models
{
    public class ShipCoord
    {
        public int ShipCoordId { get; set; }
        public int ShipId { get; set; }

        [Range(0, 9)]
        public int RowNo { get; set; }

        [Range(0, 9)]
        public int ColNo { get; set; }
    }
}
