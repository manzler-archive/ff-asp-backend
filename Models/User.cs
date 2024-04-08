using System.ComponentModel.DataAnnotations;

namespace app_api.Models
{
    public class User
    {
        [Key] 
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int PasswordHash { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

    }
}