using IntBroBack.Application.DTOs;
using IntBroBack.Application.Services;
using IntBroBack.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IntBroBack.Infrastructure.Services;

public class UserEnrollmentService : IUserEnrollmentService
{
    private readonly AppDbContext _context;

    public UserEnrollmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EnrollmentDto>> GetUserEnrollmentsAsync(string userId)
    {
        var enrollments = await _context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.EnrolledAt)
            .ToListAsync();

        return enrollments.Select(e => new EnrollmentDto
        {
            Id = e.Id,
            UserId = e.UserId,
            CourseId = e.CourseId,
            CourseTitle = e.Course.Title,
            EnrolledAt = e.EnrolledAt,
            CompletedAt = e.CompletedAt,
            IsCompleted = e.IsCompleted,
            Rating = e.Rating,
            Review = e.Review,
            ReviewDate = e.ReviewDate
        });
    }

    public async Task<IEnumerable<EnrollmentDto>> EnrollUserInCoursesAsync(string userId, IEnumerable<int> courseIds)
    {
        var uniqueCourseIds = courseIds.Distinct().ToList();

        // Filter to existing, published and active courses
        var validCourseIds = await _context.Courses
            .Where(c => uniqueCourseIds.Contains(c.Id) && c.IsActive && c.IsPublished)
            .Select(c => c.Id)
            .ToListAsync();

        if (!validCourseIds.Any())
        {
            return Enumerable.Empty<EnrollmentDto>();
        }

        // Exclude courses already enrolled
        var alreadyEnrolledCourseIds = await _context.Enrollments
            .Where(e => e.UserId == userId && validCourseIds.Contains(e.CourseId))
            .Select(e => e.CourseId)
            .ToListAsync();

        var newCourseIds = validCourseIds.Except(alreadyEnrolledCourseIds).ToList();

        if (newCourseIds.Count == 0)
        {
            return await GetUserEnrollmentsAsync(userId);
        }

        var newEnrollments = newCourseIds.Select(cid => new Enrollment
        {
            UserId = userId,
            CourseId = cid,
            EnrolledAt = DateTime.UtcNow,
            IsCompleted = false
        }).ToList();

        _context.Enrollments.AddRange(newEnrollments);

        // Increment enrollment counts
        var coursesToUpdate = await _context.Courses
            .Where(c => newCourseIds.Contains(c.Id))
            .ToListAsync();
        foreach (var course in coursesToUpdate)
        {
            course.EnrollmentCount += 1;
            course.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        // Reload with course info
        var saved = await _context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.UserId == userId && newCourseIds.Contains(e.CourseId))
            .ToListAsync();

        return saved.Select(e => new EnrollmentDto
        {
            Id = e.Id,
            UserId = e.UserId,
            CourseId = e.CourseId,
            CourseTitle = e.Course.Title,
            EnrolledAt = e.EnrolledAt,
            CompletedAt = e.CompletedAt,
            IsCompleted = e.IsCompleted,
            Rating = e.Rating,
            Review = e.Review,
            ReviewDate = e.ReviewDate
        });
    }
}



