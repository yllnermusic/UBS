using System.ComponentModel.DataAnnotations;

namespace UBS.Models
{
    public class Shot
    {
        public int ShotId { get; set; }
        public int PlayerId { get; set; }

        [Range(0, 9)]
        public int RowNo { get; set; }

        [Range(0, 9)]
        public int ColNo { get; set; }

        public bool IsHit { get; set; }
    }
}