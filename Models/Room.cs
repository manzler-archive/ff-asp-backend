using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace app_api.Models
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }
        [ForeignKey("UserId")]
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        [ForeignKey("RatingId")]
        public int RatingId { get; set; }
        public DateTime DateEntered { get; set; } = DateTime.Now;

        public Rating Rating { get; set; }
    }
}
