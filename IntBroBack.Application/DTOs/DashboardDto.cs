namespace IntBroBack.Application.DTOs;

public class DashboardStatsDto
{
    public int TotalCourses { get; set; }
    public int TotalCategories { get; set; }
    public int TotalInstructors { get; set; }
    public int TotalEnrollments { get; set; }
    public decimal TotalRevenue { get; set; }
    public int ActiveCourses { get; set; }
    public int PublishedCourses { get; set; }
    public decimal AverageCourseRating { get; set; }
}

public class MonthlyStatsDto
{
    public int Month { get; set; }
    public int Year { get; set; }
    public int Enrollments { get; set; }
    public decimal Revenue { get; set; }
    public int NewCourses { get; set; }
}

public class TopCourseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public int EnrollmentCount { get; set; }
    public decimal Rating { get; set; }
    public decimal Price { get; set; }
}

public class TopInstructorDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public string? Specialization { get; set; }
    public int CourseCount { get; set; }
    public int TotalEnrollments { get; set; }
    public decimal AverageRating { get; set; }
}

