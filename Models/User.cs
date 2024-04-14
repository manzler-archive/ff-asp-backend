using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace app_api.Models
{
    public class User : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

    }
}