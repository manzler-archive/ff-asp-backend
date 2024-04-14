using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace app_api.Models
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }
        [ForeignKey("User")]
        public string? UserId { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required string Address { get; set; }
        public required string City { get; set; }
        public string? State { get; set; }
        public int? PostalCode { get; set; }
        public required string Country { get; set; }
        public DateTime DateEntered { get; set; } = DateTime.Now;

        public virtual User? User { get; set; }
    }
}
