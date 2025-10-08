using IntBroBack.Application.DTOs;
using IntBroBack.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IntBroBack.API.Controllers;

[ApiController]
[Route("api/user/catalog")] 
public class UserCatalogController : ControllerBase
{
    private readonly ICourseService _courseService;
    private readonly ICategoryService _categoryService;
    private readonly IInstructorService _instructorService;
    private readonly ICourseContentService _courseContentService;

    public UserCatalogController(ICourseService courseService, ICategoryService categoryService, IInstructorService instructorService, ICourseContentService courseContentService)
    {
        _courseService = courseService;
        _categoryService = categoryService;
        _instructorService = instructorService;
        _courseContentService = courseContentService;
    }

    // Public: list courses (only published & active)
    [HttpGet("courses")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetCourses([FromQuery] CourseSearchDto searchDto)
    {
        // Temporarily show all active courses (not just published) for testing
        // searchDto.IsPublished = true;
        var (courses, totalCount) = await _courseService.SearchCoursesAsync(searchDto);
        return Ok(new
        {
            courses = courses, // Changed from "Courses" to "courses" to match frontend expectation
            totalCount = totalCount,
            page = searchDto.Page,
            pageSize = searchDto.PageSize,
            totalPages = (int)Math.Ceiling((double)totalCount / searchDto.PageSize)
        });
    }

    // Public: course details
    [HttpGet("courses/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<CourseDto>> GetCourse(int id)
    {
        var course = await _courseService.GetCourseByIdAsync(id);
        // Temporarily show all active courses (not just published) for testing
        if (course == null || !course.IsActive)
            return NotFound();
        return Ok(course);
    }

    // Public: categories
    [HttpGet("categories")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        return Ok(categories);
    }

    // Public: instructor details
    [HttpGet("instructors/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<InstructorDto>> GetInstructor(int id)
    {
        var instructor = await _instructorService.GetInstructorByIdAsync(id);
        if (instructor == null || !instructor.IsActive)
            return NotFound();
        return Ok(instructor);
    }

    // Public: course contents
    [HttpGet("courses/{courseId}/contents")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CourseContentDto>>> GetCourseContents(int courseId)
    {
        var contents = await _courseContentService.GetCourseContentsByCourseIdAsync(courseId);
        return Ok(contents);
    }
}



