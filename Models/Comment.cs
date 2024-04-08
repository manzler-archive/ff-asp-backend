using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace app_api.Models
{
    public class Comment
    {
        [Key]
        public int CommentId { get; set; }
        [ForeignKey("RoomId")]
        public int RoomId { get; set; }
        [ForeignKey("UserId")]
        public int UserId { get; set; }
        public string? CommentContent { get; set; }
        public string? Rating { get; set; }

        public Room? Room { get; set; }
        public User? User { get; set; }
    }
}
