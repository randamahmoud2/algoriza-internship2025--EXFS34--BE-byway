using System.ComponentModel.DataAnnotations;

namespace IntBroBack.Application.DTOs;

public class InstructorDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Bio { get; set; }
    public string? Specialization { get; set; }
    public string? ProfileImageUrl { get; set; }
    public int Rate { get; set; }
    public string? Experience { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public int CourseCount { get; set; }
    public int TotalStudents { get; set; }
}

public class CreateInstructorDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string JobTitle { get; set; } = string.Empty;
    
    [Range(0, 5)]
    public int Rate { get; set; } = 0;
    
    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;
    
    public string? ProfileImageUrl { get; set; }
}

public class UpdateInstructorDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100, MinimumLength = 2)]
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
    
    [Range(0, 5)]
    public int Rate { get; set; } = 0;
    
    [StringLength(500)]
    public string? Experience { get; set; }
    
    public bool IsActive { get; set; } = true;


}

public class InstructorSearchDto
{
    public string? SearchTerm { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

