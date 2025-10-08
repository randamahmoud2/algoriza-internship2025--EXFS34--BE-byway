using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IntBroBack.Domain.Entities;

public class Enrollment
{
    public int Id { get; set; }
    
    [Required]
    public string UserId { get; set; } = string.Empty; // Identity User ID
    
    public int CourseId { get; set; }
    
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? CompletedAt { get; set; }
    
    public bool IsCompleted { get; set; } = false;
    
    [Column(TypeName = "decimal(3,2)")]
    public decimal? Rating { get; set; }
    
    [StringLength(500)]
    public string? Review { get; set; }
    
    public DateTime? ReviewDate { get; set; }
    
    // Navigation properties
    public virtual Course Course { get; set; } = null!;
}
