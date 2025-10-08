using IntBroBack.Application.DTOs;
using IntBroBack.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace IntBroBack.API.Controllers;

[ApiController]
[Authorize]
[Route("api/user/enrollments")]
public class UserEnrollmentController : ControllerBase
{
    private readonly IUserEnrollmentService _enrollmentService;

    public UserEnrollmentController(IUserEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<EnrollmentDto>>> GetMyEnrollments()
    {
        // Try multiple claim types to find the user ID
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? 
                    User.FindFirstValue("sub") ?? 
                    User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? 
                    string.Empty;
        
        if (string.IsNullOrEmpty(userId)) 
        {
            return Unauthorized("User ID not found in token");
        }
        
        var result = await _enrollmentService.GetUserEnrollmentsAsync(userId);
        return Ok(result);
    }

    public record CheckoutRequest(IEnumerable<int> CourseIds);

    [HttpPost("checkout")]
    public async Task<ActionResult<IEnumerable<EnrollmentDto>>> Checkout(CheckoutRequest request)
    {
        // Try multiple claim types to find the user ID
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? 
                    User.FindFirstValue("sub") ?? 
                    User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? 
                    string.Empty;
        
        if (string.IsNullOrEmpty(userId)) 
        {
            return Unauthorized("User ID not found in token");
        }
        
        if (request.CourseIds == null || !request.CourseIds.Any()) 
        {
            return BadRequest("No courses provided");
        }

        var result = await _enrollmentService.EnrollUserInCoursesAsync(userId, request.CourseIds);
        return Ok(result);
    }
}



