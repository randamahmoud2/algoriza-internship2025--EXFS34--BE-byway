using IntBroBack.Application.DTOs;

namespace IntBroBack.Application.Services;

public interface ICourseContentService
{
    Task<IEnumerable<CourseContentDto>> GetCourseContentsByCourseIdAsync(int courseId);
    Task<CourseContentDto> CreateCourseContentAsync(CreateCourseContentDto dto);
    Task<CourseContentDto> UpdateCourseContentAsync(int id, CreateCourseContentDto dto);
    Task<bool> DeleteCourseContentAsync(int id);
}




