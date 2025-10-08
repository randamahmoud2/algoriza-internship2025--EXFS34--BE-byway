using IntBroBack.Application.DTOs;
using IntBroBack.Application.Services;
using IntBroBack.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IntBroBack.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        var totalCourses = await _context.Courses.CountAsync(c => c.IsActive);
        var totalCategories = await _context.Categories.CountAsync(c => c.IsActive);
        var totalInstructors = await _context.Instructors.CountAsync(i => i.IsActive);
        var totalEnrollments = await _context.Enrollments.CountAsync();
        var activeCourses = await _context.Courses.CountAsync(c => c.IsActive && c.IsPublished);
        var publishedCourses = await _context.Courses.CountAsync(c => c.IsPublished);
        
        var totalRevenue = await _context.Enrollments
            .Include(e => e.Course)
            .SumAsync(e => e.Course.Price);
            
        var averageRating = await _context.Courses
            .Where(c => c.RatingCount > 0)
            .AverageAsync(c => (double?)c.Rating) ?? 0;

        return new DashboardStatsDto
        {
            TotalCourses = totalCourses,
            TotalCategories = totalCategories,
            TotalInstructors = totalInstructors,
            TotalEnrollments = totalEnrollments,
            TotalRevenue = totalRevenue,
            ActiveCourses = activeCourses,
            PublishedCourses = publishedCourses,
            AverageCourseRating = (decimal)averageRating
        };
    }

    public async Task<IEnumerable<MonthlyStatsDto>> GetMonthlyStatsAsync(int year)
    {
        var enrollments = await _context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.EnrolledAt.Year == year)
            .ToListAsync();

        var courses = await _context.Courses
            .Where(c => c.CreatedAt.Year == year)
            .ToListAsync();

        var monthlyStats = new List<MonthlyStatsDto>();

        for (int month = 1; month <= 12; month++)
        {
            var monthEnrollments = enrollments.Where(e => e.EnrolledAt.Month == month).ToList();
            var monthCourses = courses.Where(c => c.CreatedAt.Month == month).ToList();

            monthlyStats.Add(new MonthlyStatsDto
            {
                Month = month,
                Year = year,
                Enrollments = monthEnrollments.Count,
                Revenue = monthEnrollments.Sum(e => e.Course.Price),
                NewCourses = monthCourses.Count
            });
        }

        return monthlyStats;
    }

    public async Task<IEnumerable<TopCourseDto>> GetTopCoursesAsync(int count = 5)
    {
        var topCourses = await _context.Courses
            .Include(c => c.Instructor)
            .Where(c => c.IsActive && c.IsPublished)
            .OrderByDescending(c => c.EnrollmentCount)
            .ThenByDescending(c => c.Rating)
            .Take(count)
            .Select(c => new TopCourseDto
            {
                Id = c.Id,
                Title = c.Title,
                InstructorName = c.Instructor.FullName,
                EnrollmentCount = c.EnrollmentCount,
                Rating = c.Rating,
                Price = c.Price
            })
            .ToListAsync();

        return topCourses;
    }

    public async Task<IEnumerable<TopInstructorDto>> GetTopInstructorsAsync(int count = 5)
    {
        var topInstructors = await _context.Instructors
            .Include(i => i.Courses)
            .Where(i => i.IsActive)
            .Select(i => new TopInstructorDto
            {
                Id = i.Id,
                FullName = i.FullName,
                ProfileImageUrl = i.ProfileImageUrl,
                Specialization = i.Specialization,
                CourseCount = i.Courses.Count(c => c.IsActive),
                TotalEnrollments = i.Courses.Sum(c => c.EnrollmentCount),
                AverageRating = (decimal)i.Rate // Use the instructor's own rating set by admin
            })
            .OrderByDescending(i => i.AverageRating)
            .ThenByDescending(i => i.TotalEnrollments)
            .Take(count)
            .ToListAsync();

        return topInstructors;
    }
}
