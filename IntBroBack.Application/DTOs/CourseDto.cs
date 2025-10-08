using System.ComponentModel.DataAnnotations;

namespace IntBroBack.Application.DTOs;

public class CourseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Level { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public int DurationHours { get; set; }
    public int EnrollmentCount { get; set; }
    public decimal Rating { get; set; }
    public int RatingCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public bool IsPublished { get; set; }
    public int InstructorId { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Certification { get; set; }
    public int TotalLectures { get; set; } = 0;
}

public class CreateCourseDto
{
    [Required]
    [StringLength(200, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Level { get; set; } = "Beginner";
    
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative")]
    public decimal Price { get; set; }
    
    [StringLength(500)]
    public string? ImageUrl { get; set; }
    
    [StringLength(500)]
    public string? VideoUrl { get; set; }
    
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Duration must be at least 1 hour")]
    public int DurationHours { get; set; }
    
    [Required]
    public int InstructorId { get; set; }
    
    [Required]
    public int CategoryId { get; set; }
    
    [StringLength(1000)]
    public string? Certification { get; set; }
    
    [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5")]
    public decimal Rating { get; set; } = 0;
}

public class UpdateCourseDto
{
    [Required]
    [StringLength(200, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Level { get; set; } = "Beginner";
    
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative")]
    public decimal Price { get; set; }
    
    [StringLength(500)]
    public string? ImageUrl { get; set; }
    
    [StringLength(500)]
    public string? VideoUrl { get; set; }
    
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Duration must be at least 1 hour")]
    public int DurationHours { get; set; }
    
    [Required]
    public int InstructorId { get; set; }
    
    [Required]
    public int CategoryId { get; set; }
    
    public bool IsActive { get; set; } = true;
    public bool IsPublished { get; set; } = false;
    
    [StringLength(1000)]
    public string? Certification { get; set; }
    
    [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5")]
    public decimal Rating { get; set; } = 0;
}

public class CourseSearchDto
{
    public string? SearchTerm { get; set; }
    public string? Level { get; set; }
    public int? CategoryId { get; set; }
    public int? InstructorId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? IsPublished { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string SortBy { get; set; } = "CreatedAt";
    public string SortDirection { get; set; } = "desc";
}

public class CourseContentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int LecturesNumber { get; set; }
    public int TimeMinutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public int CourseId { get; set; }
}

public class CreateCourseContentDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [Range(1, int.MaxValue)]
    public int LecturesNumber { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int TimeMinutes { get; set; }
    
    [Required]
    public int CourseId { get; set; }
}

