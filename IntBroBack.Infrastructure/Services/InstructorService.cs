using AutoMapper;
using IntBroBack.Application.DTOs;
using IntBroBack.Application.Services;
using IntBroBack.Domain.Entities;
using IntBroBack.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IntBroBack.Infrastructure.Services;

public class InstructorService : IInstructorService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public InstructorService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<(IEnumerable<InstructorDto> Instructors, int TotalCount)> GetAllInstructorsAsync(int page = 1, int pageSize = 10, string? searchTerm = null)
    {
        var query = _context.Instructors
            .Include(i => i.Courses)
            .Where(i => i.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(i => 
                i.FirstName.Contains(searchTerm) || 
                i.LastName.Contains(searchTerm) || 
                i.Email.Contains(searchTerm) ||
                i.Specialization!.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync();
        
        var instructors = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var instructorDtos = instructors.Select(i => new InstructorDto
        {
            Id = i.Id,
            FirstName = i.FirstName,
            LastName = i.LastName,
            FullName = i.FullName,
            Email = i.Email,
            PhoneNumber = i.PhoneNumber,
            Bio = i.Bio,
            Specialization = i.Specialization,
            ProfileImageUrl = i.ProfileImageUrl,
            Rate = i.Rate,
            Experience = i.Experience,
            CreatedAt = i.CreatedAt,
            UpdatedAt = i.UpdatedAt,
            IsActive = i.IsActive,
            CourseCount = i.Courses.Count(c => c.IsActive),
            TotalStudents = i.Courses.Where(c => c.IsActive).Sum(c => c.EnrollmentCount)
        });

        return (instructorDtos, totalCount);
    }

    public async Task<InstructorDto?> GetInstructorByIdAsync(int id)
    {
        var instructor = await _context.Instructors
            .Include(i => i.Courses)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (instructor == null) return null;

        return new InstructorDto
        {
            Id = instructor.Id,
            FirstName = instructor.FirstName,
            LastName = instructor.LastName,
            FullName = instructor.FullName,
            Email = instructor.Email,
            PhoneNumber = instructor.PhoneNumber,
            Bio = instructor.Bio,
            Specialization = instructor.Specialization,
            ProfileImageUrl = instructor.ProfileImageUrl,
            Rate = instructor.Rate,
            Experience = instructor.Experience,
            CreatedAt = instructor.CreatedAt,
            UpdatedAt = instructor.UpdatedAt,
            IsActive = instructor.IsActive,
            CourseCount = instructor.Courses.Count(c => c.IsActive),
            TotalStudents = instructor.Courses.Where(c => c.IsActive).Sum(c => c.EnrollmentCount)
        };
    }

    public async Task<InstructorDto> CreateInstructorAsync(CreateInstructorDto dto)
    {
        // Generate unique email based on name
        var email = $"{dto.Name.ToLower().Replace(" ", ".")}@instructor.com";
        
        // Check if email already exists
        var existingInstructor = await _context.Instructors
            .FirstOrDefaultAsync(i => i.Email == email);
        
        if (existingInstructor != null)
        {
            email = $"{dto.Name.ToLower().Replace(" ", ".")}{DateTime.Now.Ticks}@instructor.com";
        }

        // Split name into first and last name
        var nameParts = dto.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var firstName = nameParts.Length > 0 ? nameParts[0] : dto.Name;
        var lastName = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : "";

        var instructor = new Instructor
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PhoneNumber = "", // Default empty phone
            Bio = dto.Description,
            Specialization = dto.JobTitle,
            ProfileImageUrl = dto.ProfileImageUrl,
            Rate = dto.Rate,
            Experience = "", // Default empty experience
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Instructors.Add(instructor);
        await _context.SaveChangesAsync();

        return new InstructorDto
        {
            Id = instructor.Id,
            FirstName = instructor.FirstName,
            LastName = instructor.LastName,
            FullName = instructor.FullName,
            Email = instructor.Email,
            PhoneNumber = instructor.PhoneNumber,
            Bio = instructor.Bio,
            Specialization = instructor.Specialization,
            ProfileImageUrl = instructor.ProfileImageUrl,
            Rate = instructor.Rate,
            Experience = instructor.Experience,
            CreatedAt = instructor.CreatedAt,
            UpdatedAt = instructor.UpdatedAt,
            IsActive = instructor.IsActive,
            CourseCount = 0
        };
    }

    public async Task<InstructorDto> UpdateInstructorAsync(int id, UpdateInstructorDto dto)
    {
        var instructor = await _context.Instructors.FindAsync(id);
        if (instructor == null)
            throw new ArgumentException("Instructor not found");

        instructor.FirstName = dto.FirstName;
        instructor.LastName = dto.LastName;
        instructor.Email = dto.Email;
        instructor.PhoneNumber = dto.PhoneNumber;
        instructor.Bio = dto.Bio;
        instructor.Specialization = dto.Specialization;
        instructor.ProfileImageUrl = dto.ProfileImageUrl;
        instructor.Rate = dto.Rate;
        instructor.Experience = dto.Experience;
        instructor.IsActive = dto.IsActive;
        instructor.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new InstructorDto
        {
            Id = instructor.Id,
            FirstName = instructor.FirstName,
            LastName = instructor.LastName,
            FullName = instructor.FullName,
            Email = instructor.Email,
            PhoneNumber = instructor.PhoneNumber,
            Bio = instructor.Bio,
            Specialization = instructor.Specialization,
            ProfileImageUrl = instructor.ProfileImageUrl,
            Rate = instructor.Rate,
            Experience = instructor.Experience,
            CreatedAt = instructor.CreatedAt,
            UpdatedAt = instructor.UpdatedAt,
            IsActive = instructor.IsActive,
            CourseCount = await _context.Courses.CountAsync(c => c.InstructorId == id && c.IsActive)
        };
    }

    public async Task<bool> DeleteInstructorAsync(int id)
    {
        var instructor = await _context.Instructors.FindAsync(id);
        if (instructor == null) return false;

        // Get all courses associated with this instructor
        var instructorCourses = await _context.Courses
            .Where(c => c.InstructorId == id && c.IsActive)
            .ToListAsync();

        // Scenario 1: Instructor has no courses - delete directly
        if (!instructorCourses.Any())
        {
            instructor.IsActive = false;
            instructor.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        // Check if any of the instructor's courses have been purchased (have enrollments)
        var courseIds = instructorCourses.Select(c => c.Id).ToList();
        var hasPurchasedCourses = await _context.Enrollments
            .AnyAsync(e => courseIds.Contains(e.CourseId));

        // Scenario 3: Instructor has courses that have been purchased - cannot delete
        if (hasPurchasedCourses)
        {
            throw new InvalidOperationException("This instructor cannot be deleted because they are linked to courses that have already been purchased.");
        }

        // Scenario 2: Instructor has courses but none are purchased - delete courses first, then instructor
        foreach (var course in instructorCourses)
        {
            course.IsActive = false;
            course.UpdatedAt = DateTime.UtcNow;
        }

        // Soft delete the instructor
        instructor.IsActive = false;
        instructor.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> InstructorExistsAsync(int id)
    {
        return await _context.Instructors.AnyAsync(i => i.Id == id);
    }

    public async Task<IEnumerable<InstructorDto>> SearchInstructorsAsync(string searchTerm)
    {
        var instructors = await _context.Instructors
            .Include(i => i.Courses)
            .Where(i => i.IsActive && 
                       (i.FirstName.Contains(searchTerm) || 
                        i.LastName.Contains(searchTerm) || 
                        i.Email.Contains(searchTerm) ||
                        i.Specialization!.Contains(searchTerm)))
            .ToListAsync();

        return instructors.Select(i => new InstructorDto
        {
            Id = i.Id,
            FirstName = i.FirstName,
            LastName = i.LastName,
            FullName = i.FullName,
            Email = i.Email,
            PhoneNumber = i.PhoneNumber,
            Bio = i.Bio,
            Specialization = i.Specialization,
            ProfileImageUrl = i.ProfileImageUrl,
            Rate = i.Rate,
            Experience = i.Experience,
            CreatedAt = i.CreatedAt,
            UpdatedAt = i.UpdatedAt,
            IsActive = i.IsActive,
            CourseCount = i.Courses.Count(c => c.IsActive)
        });
    }
}

