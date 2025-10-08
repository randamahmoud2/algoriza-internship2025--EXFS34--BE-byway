using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IntBroBack.Domain.Entities;

public class Instructor
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string? PhoneNumber { get; set; }
    
    [StringLength(500)]
    public string? Bio { get; set; }
    
    [StringLength(255)]
    public string? Specialization { get; set; }
    
    [StringLength(500)]
    public string? ProfileImageUrl { get; set; }
    
    [Column("Rate")]
    public int Rate { get; set; } = 0;
    
    [StringLength(500)]
    public string? Experience { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    
    public string FullName => $"{FirstName} {LastName}";
}

