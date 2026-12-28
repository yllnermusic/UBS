
using System.ComponentModel.DataAnnotations;

namespace UBS.Models
{
    public class ShipType
    {
        public int ShipTypeId { get; set; }

        [StringLength(20)]
        public string Name { get; set; } = string.Empty;

        [Range(2, 5)]
        public int Length { get; set; }
    }
}

