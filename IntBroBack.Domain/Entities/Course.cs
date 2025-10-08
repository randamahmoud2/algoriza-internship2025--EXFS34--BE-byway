using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IntBroBack.Domain.Entities;

public class Course
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [StringLength(1000)]
    public string? Certification { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Level { get; set; } = "Beginner"; // Beginner, Intermediate, Advanced
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }
    
    [StringLength(255)]
    public string? ImageUrl { get; set; }
    
    [StringLength(500)]
    public string? VideoUrl { get; set; }
    
    public int DurationHours { get; set; }
    
    public int EnrollmentCount { get; set; } = 0;
    
    [Column(TypeName = "decimal(3,2)")]
    public decimal Rating { get; set; } = 0;
    
    public int RatingCount { get; set; } = 0;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public bool IsPublished { get; set; } = false;
    
    // Foreign Keys
    public int InstructorId { get; set; }
    public int CategoryId { get; set; }
    
    // Navigation properties
    public virtual Instructor Instructor { get; set; } = null!;
    public virtual Category Category { get; set; } = null!;
    public virtual ICollection<CourseContent> CourseContents { get; set; } = new List<CourseContent>();
}

