using IntBroBack.Application.DTOs;

namespace IntBroBack.Application.Services;

public interface ICourseService
{
    Task<(IEnumerable<CourseDto> Courses, int TotalCount)> GetAllCoursesAsync(int page = 1, int pageSize = 10, string? searchTerm = null);
    Task<CourseDto?> GetCourseByIdAsync(int id);
    Task<CourseDto> CreateCourseAsync(CreateCourseDto dto);
    Task<CourseDto> UpdateCourseAsync(int id, UpdateCourseDto dto);
    Task<bool> DeleteCourseAsync(int id);
    Task<bool> CourseExistsAsync(int id);
    Task<(IEnumerable<CourseDto> Courses, int TotalCount)> SearchCoursesAsync(CourseSearchDto searchDto);
    Task<IEnumerable<CourseDto>> GetCoursesByInstructorAsync(int instructorId);
    Task<IEnumerable<CourseDto>> GetCoursesByCategoryAsync(int categoryId);
}

