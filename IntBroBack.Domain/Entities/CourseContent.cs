using System.ComponentModel.DataAnnotations;

namespace IntBroBack.Domain.Entities;

public class CourseContent
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public int LecturesNumber { get; set; }
    
    public int TimeMinutes { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    
    // Foreign Key
    public int CourseId { get; set; }
    
    // Navigation property
    public virtual Course Course { get; set; } = null!;
}




