using IntBroBack.Application.DTOs;
using IntBroBack.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IntBroBack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseContentsController : ControllerBase
{
    private readonly ICourseContentService _courseContentService;

    public CourseContentsController(ICourseContentService courseContentService)
    {
        _courseContentService = courseContentService;
    }

    /// <summary>
    /// Get course contents by course ID
    /// </summary>
    [HttpGet("course/{courseId}")]
    public async Task<ActionResult<IEnumerable<CourseContentDto>>> GetCourseContents(int courseId)
    {
        var contents = await _courseContentService.GetCourseContentsByCourseIdAsync(courseId);
        return Ok(contents);
    }

    /// <summary>
    /// Create new course content
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CourseContentDto>> CreateCourseContent(CreateCourseContentDto dto)
    {
        try
        {
            var content = await _courseContentService.CreateCourseContentAsync(dto);
            return CreatedAtAction(nameof(GetCourseContents), new { courseId = dto.CourseId }, content);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Update course content
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CourseContentDto>> UpdateCourseContent(int id, CreateCourseContentDto dto)
    {
        try
        {
            var content = await _courseContentService.UpdateCourseContentAsync(id, dto);
            return Ok(content);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Delete course content
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCourseContent(int id)
    {
        var result = await _courseContentService.DeleteCourseContentAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
