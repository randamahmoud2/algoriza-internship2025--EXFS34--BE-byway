using IntBroBack.Application.DTOs;
using IntBroBack.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IntBroBack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    /// <summary>
    /// Get dashboard statistics
    /// </summary>
    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats()
    {
        var stats = await _dashboardService.GetDashboardStatsAsync();
        return Ok(stats);
    }

    /// <summary>
    /// Get monthly statistics for a specific year
    /// </summary>
    [HttpGet("monthly-stats/{year}")]
    public async Task<ActionResult<IEnumerable<MonthlyStatsDto>>> GetMonthlyStats(int year)
    {
        var stats = await _dashboardService.GetMonthlyStatsAsync(year);
        return Ok(stats);
    }

    /// <summary>
    /// Get top courses by enrollment
    /// </summary>
    [HttpGet("top-courses")]
    public async Task<ActionResult<IEnumerable<TopCourseDto>>> GetTopCourses([FromQuery] int count = 5)
    {
        var courses = await _dashboardService.GetTopCoursesAsync(count);
        return Ok(courses);
    }

    /// <summary>
    /// Get top instructors by enrollment
    /// </summary>
    [HttpGet("top-instructors")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<TopInstructorDto>>> GetTopInstructors([FromQuery] int count = 5)
    {
        var instructors = await _dashboardService.GetTopInstructorsAsync(count);
        return Ok(instructors);
    }
}

