using IntBroBack.Application.DTOs;
using IntBroBack.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IntBroBack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InstructorsController : ControllerBase
{
    private readonly IInstructorService _instructorService;

    public InstructorsController(IInstructorService instructorService)
    {
        _instructorService = instructorService;
    }

    /// <summary>
    /// Get all instructors with optional search and pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<object>> GetInstructors([FromQuery] InstructorSearchDto searchDto)
    {
        try
        {
            var (instructors, totalCount) = await _instructorService.GetAllInstructorsAsync(
                searchDto.Page, 
                searchDto.PageSize, 
                searchDto.SearchTerm);
            
            return Ok(new
            {
                Instructors = instructors,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / searchDto.PageSize)
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while fetching instructors", error = ex.Message });
        }
    }

    /// <summary>
    /// Get instructor by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<InstructorDto>> GetInstructor(int id)
    {
        var instructor = await _instructorService.GetInstructorByIdAsync(id);
        if (instructor == null)
            return NotFound();

        return Ok(instructor);
    }

    /// <summary>
    /// Create a new instructor
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<InstructorDto>> CreateInstructor([FromForm] CreateInstructorDto dto)
    {
        try
        {
            // Debug: Log the received data
            Console.WriteLine($"Received data: Name={dto.Name}, JobTitle={dto.JobTitle}, Rate={dto.Rate}, Description={dto.Description}");
            
            // Validate the DTO
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { message = "Validation failed", errors = errors });
            }
            
            // Handle file upload if provided
            if (Request.Form.Files.Count > 0)
            {
                var file = Request.Form.Files[0];
                if (file != null && file.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "instructors");
                    
                    // Create directory if it doesn't exist
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    
                    // Generate unique filename
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    
                    // Save file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    
                    // Set the relative path for database storage
                    dto.ProfileImageUrl = $"/uploads/instructors/{fileName}";
                }
            }
            
            var instructor = await _instructorService.CreateInstructorAsync(dto);
            return CreatedAtAction(nameof(GetInstructor), new { id = instructor.Id }, instructor);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating instructor", error = ex.Message });
        }
    }

    /// <summary>
    /// Update an instructor
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<InstructorDto>> UpdateInstructor(int id, UpdateInstructorDto dto)
    {
        try
        {
            Console.WriteLine($"UpdateInstructor received for ID {id}:");
            Console.WriteLine($"  FirstName: {dto.FirstName}");
            Console.WriteLine($"  LastName: {dto.LastName}");
            Console.WriteLine($"  Email: {dto.Email}");
            Console.WriteLine($"  Rate: {dto.Rate}");
            Console.WriteLine($"  Experience: {dto.Experience}");
            
            // Check ModelState for validation errors
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                Console.WriteLine($"Validation errors: {string.Join(", ", errors)}");
                return BadRequest(new { message = "Validation failed", errors = errors });
            }
            
            var instructor = await _instructorService.UpdateInstructorAsync(id, dto);
            return Ok(instructor);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"ArgumentException: {ex.Message}");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
            return StatusCode(500, new { message = "An error occurred while updating instructor", error = ex.Message });
        }
    }

    /// <summary>
    /// Delete an instructor
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteInstructor(int id)
    {
        try
        {
            var result = await _instructorService.DeleteInstructorAsync(id);
            if (!result)
                return NotFound(new { message = "Instructor not found" });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            // Return 409 Conflict for business rule violations (purchased courses)
            return Conflict(new { 
                message = ex.Message,
                errorCode = "INSTRUCTOR_HAS_PURCHASED_COURSES"
            });
        }
    }

    /// <summary>
    /// Search instructors
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<InstructorDto>>> SearchInstructors([FromQuery] string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return BadRequest("Search term is required");

        var instructors = await _instructorService.SearchInstructorsAsync(searchTerm);
        return Ok(instructors);
    }
}

