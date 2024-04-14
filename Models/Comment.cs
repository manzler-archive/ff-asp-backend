using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace app_api.Models
{
    public class Comment
    {
        [Key]
        public int CommentId { get; set; }
        [ForeignKey("User")]
        public string? UserId { get; set; }
        [ForeignKey("Room")]
        public int RoomId { get; set; }
        public string? CommentContent { get; set; }
        public string? Rating { get; set; }

        public required virtual Room Room { get; set; }
        public virtual User? User { get; set; }
    }
}
