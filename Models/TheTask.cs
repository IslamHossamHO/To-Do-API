using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace To_Do.Models
{
    public class TheTask
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }

        [Required]
        public bool IsCompleted { get; set; }

        [Required]
        public TaskPriorities Priority { get; set; }
        public DateTime CreatedAt { get; set; }

        public int UserID { get; set; }

        [ForeignKey(nameof(UserID))]
        public User User { get; set; }
    }

    public enum TaskPriorities
    {
        Low = 0,
        Medium = 2,
        High = 3,
    }
}
