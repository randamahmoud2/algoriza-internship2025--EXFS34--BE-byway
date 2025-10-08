using IntBroBack.Application.DTOs;

namespace IntBroBack.Application.Services;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync();
    Task<IEnumerable<MonthlyStatsDto>> GetMonthlyStatsAsync(int year);
    Task<IEnumerable<TopCourseDto>> GetTopCoursesAsync(int count = 5);
    Task<IEnumerable<TopInstructorDto>> GetTopInstructorsAsync(int count = 5);
}

