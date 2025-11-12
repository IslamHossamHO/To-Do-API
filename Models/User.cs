using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace To_Do.Models
{
    [Index(nameof(Email) , IsUnique = true)]
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public UserRoles Role { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<TheTask> Tasks { get; set; }
    }

    public enum UserRoles
    {
        User,
        Admin
    }
}
