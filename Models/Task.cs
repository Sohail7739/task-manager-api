using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.Models
{
    public enum TaskStatus
    {
        Pending = 0,
        InProgress = 1,
        Done = 2
    }

    public class Task
    {
        public int Id { get; set; }
        
        [Required]
        [MinLength(1)]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(1000)]
        public string? Description { get; set; }
        
        public TaskStatus Status { get; set; } = TaskStatus.Pending;
        
        public DateTime? DueDate { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Foreign key
        public int UserId { get; set; }
        
        // Navigation property
        public User User { get; set; } = null!;
    }
}
