using IntBroBack.Application.DTOs;
using IntBroBack.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace IntBroBack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    /// <summary>
    /// Get all courses with optional search and pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<object>> GetCourses([FromQuery] CourseSearchDto searchDto)
    {
        try
        {
            Console.WriteLine($"GetCourses called with Page={searchDto.Page}, PageSize={searchDto.PageSize}, SearchTerm={searchDto.SearchTerm}");
            
            var (courses, totalCount) = await _courseService.GetAllCoursesAsync(
                searchDto.Page, 
                searchDto.PageSize, 
                searchDto.SearchTerm);
            
            Console.WriteLine($"GetCourses returning {courses.Count()} courses");
            
            return Ok(new
            {
                Courses = courses,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / searchDto.PageSize)
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetCourses: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            return StatusCode(500, new { message = "An error occurred while fetching courses", error = ex.Message });
        }
    }

    /// <summary>
    /// Get course by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<CourseDto>> GetCourse(int id)
    {
        var course = await _courseService.GetCourseByIdAsync(id);
        if (course == null)
            return NotFound();

        return Ok(course);
    }

    /// <summary>
    /// Create a new course
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CourseDto>> CreateCourse([FromBody] CreateCourseDto dto)
    {
        try
        {
            Console.WriteLine($"CreateCourse called");
            Console.WriteLine($"Request Content-Type: {Request.ContentType}");
            Console.WriteLine($"Received DTO: Title={dto?.Title}, Rating={dto?.Rating}");
            
            if (dto == null)
            {
                Console.WriteLine("DTO is null");
                return BadRequest("Invalid course data");
            }
            
            Console.WriteLine($"CreateCourse received DTO: Title={dto.Title}, Rating={dto.Rating}"); // Debug log
            
            // Check ModelState for validation errors
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                Console.WriteLine($"Validation errors: {string.Join(", ", errors)}"); // Debug log
                return BadRequest(new { message = "Validation failed", errors = errors });
            }
            
            var course = await _courseService.CreateCourseAsync(dto);
            return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"ArgumentException: {ex.Message}"); // Debug log
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}"); // Debug log
            return StatusCode(500, new { message = "An error occurred while creating course", error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new course with image upload
    /// </summary>
    [HttpPost("with-image")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CourseDto>> CreateCourseWithImage([FromForm] CreateCourseDto dto, IFormFile imageFile)
    {
        try
        {
            Console.WriteLine($"CreateCourseWithImage called");
            Console.WriteLine($"Request Content-Type: {Request.ContentType}");
            Console.WriteLine($"Form Files Count: {Request.Form.Files.Count}");
            Console.WriteLine($"Received DTO: Title={dto?.Title}, Rating={dto?.Rating}");
            
            if (dto == null)
            {
                Console.WriteLine("DTO is null");
                return BadRequest("Invalid course data");
            }
            
            // Handle file upload
            if (imageFile != null && imageFile.Length > 0)
            {
                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest(new { message = "Only JPG, JPEG, PNG, or GIF image formats are allowed." });
                }
                
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "courses");
                
                // Create directory if it doesn't exist
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                
                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                
                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }
                
                // Set the relative path for database storage
                dto.ImageUrl = $"/uploads/courses/{fileName}";
            }
            
            Console.WriteLine($"CreateCourseWithImage received DTO: Title={dto.Title}, Rating={dto.Rating}"); // Debug log
            
            // Check ModelState for validation errors
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                Console.WriteLine($"Validation errors: {string.Join(", ", errors)}"); // Debug log
                return BadRequest(new { message = "Validation failed", errors = errors });
            }
            
            var course = await _courseService.CreateCourseAsync(dto);
            return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"ArgumentException: {ex.Message}"); // Debug log
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}"); // Debug log
            return StatusCode(500, new { message = "An error occurred while creating course", error = ex.Message });
        }
    }

    /// <summary>
    /// Update a course
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CourseDto>> UpdateCourse(int id, [FromBody] UpdateCourseDto dto)
    {
        try
        {
            Console.WriteLine($"UpdateCourse called for ID {id}");
            Console.WriteLine($"Request Content-Type: {Request.ContentType}");
            Console.WriteLine($"Received DTO: Title={dto?.Title}, Rating={dto?.Rating}");
            
            if (dto == null)
            {
                Console.WriteLine("DTO is null");
                return BadRequest("Invalid course data");
            }
            
            Console.WriteLine($"UpdateCourse received for ID {id}: Title={dto.Title}, Rating={dto.Rating}"); // Debug log
            
            // Check ModelState for validation errors
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                Console.WriteLine($"Validation errors: {string.Join(", ", errors)}"); // Debug log
                return BadRequest(new { message = "Validation failed", errors = errors });
            }
            
            var course = await _courseService.UpdateCourseAsync(id, dto);
            return Ok(course);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"ArgumentException: {ex.Message}"); // Debug log
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}"); // Debug log
            return StatusCode(500, new { message = "An error occurred while updating course", error = ex.Message });
        }
    }

    /// <summary>
    /// Update a course with image upload
    /// </summary>
    [HttpPut("{id}/with-image")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CourseDto>> UpdateCourseWithImage(int id, [FromForm] UpdateCourseDto dto, IFormFile imageFile)
    {
        try
        {
            Console.WriteLine($"UpdateCourseWithImage called for ID {id}");
            Console.WriteLine($"Request Content-Type: {Request.ContentType}");
            Console.WriteLine($"Form Files Count: {Request.Form.Files.Count}");
            Console.WriteLine($"Received DTO: Title={dto?.Title}, Rating={dto?.Rating}");
            
            if (dto == null)
            {
                Console.WriteLine("DTO is null");
                return BadRequest("Invalid course data");
            }
            
            // Handle file upload
            if (imageFile != null && imageFile.Length > 0)
            {
                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest(new { message = "Only JPG, JPEG, PNG, or GIF image formats are allowed." });
                }
                
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "courses");
                
                // Create directory if it doesn't exist
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                
                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                
                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }
                
                // Set the relative path for database storage
                dto.ImageUrl = $"/uploads/courses/{fileName}";
            }
            
            Console.WriteLine($"UpdateCourseWithImage received for ID {id}: Title={dto.Title}, Rating={dto.Rating}"); // Debug log
            
            // Check ModelState for validation errors
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                Console.WriteLine($"Validation errors: {string.Join(", ", errors)}"); // Debug log
                return BadRequest(new { message = "Validation failed", errors = errors });
            }
            
            var course = await _courseService.UpdateCourseAsync(id, dto);
            return Ok(course);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"ArgumentException: {ex.Message}"); // Debug log
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}"); // Debug log
            return StatusCode(500, new { message = "An error occurred while updating course", error = ex.Message });
        }
    }

    /// <summary>
    /// Delete a course
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var result = await _courseService.DeleteCourseAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Get courses by instructor
    /// </summary>
    [HttpGet("instructor/{instructorId}")]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetCoursesByInstructor(int instructorId)
    {
        var courses = await _courseService.GetCoursesByInstructorAsync(instructorId);
        return Ok(courses);
    }

    /// <summary>
    /// Get courses by category
    /// </summary>
    [HttpGet("category/{categoryId}")]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetCoursesByCategory(int categoryId)
    {
        var courses = await _courseService.GetCoursesByCategoryAsync(categoryId);
        return Ok(courses);
    }
}

