using System.ComponentModel.DataAnnotations;

namespace IntBroBack.Application.DTOs;

public class EnrollmentDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public DateTime EnrolledAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsCompleted { get; set; }
    public decimal? Rating { get; set; }
    public string? Review { get; set; }
    public DateTime? ReviewDate { get; set; }
}

public class CreateEnrollmentDto
{
    [Required]
    public string UserId { get; set; } = string.Empty;
    
    [Required]
    public int CourseId { get; set; }
}

public class UpdateEnrollmentDto
{
    public bool IsCompleted { get; set; }
    public decimal? Rating { get; set; }
    public string? Review { get; set; }
}

