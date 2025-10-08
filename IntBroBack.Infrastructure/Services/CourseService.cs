using AutoMapper;
using IntBroBack.Application.DTOs;
using IntBroBack.Application.Services;
using IntBroBack.Domain.Entities;
using IntBroBack.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IntBroBack.Infrastructure.Services;

public class CourseService : ICourseService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public CourseService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<(IEnumerable<CourseDto> Courses, int TotalCount)> GetAllCoursesAsync(int page = 1, int pageSize = 10, string? searchTerm = null)
    {
        try
        {
            Console.WriteLine($"GetAllCoursesAsync called with page={page}, pageSize={pageSize}, searchTerm={searchTerm}");
            
            // Build base query without includes first
            var baseQuery = _context.Courses.Where(c => c.IsActive);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                baseQuery = baseQuery.Where(c => c.Title.Contains(searchTerm));
            }

            // Get total count first
            var totalCount = await baseQuery.CountAsync();
            Console.WriteLine($"Total count: {totalCount}");

            // Get courses with includes in a separate query
            var coursesQuery = _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Category)
                .Include(c => c.CourseContents)
                .Where(c => c.IsActive);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                coursesQuery = coursesQuery.Where(c => c.Title.Contains(searchTerm));
            }

            var courses = await coursesQuery
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            Console.WriteLine($"Retrieved {courses.Count} courses");

            // Map to DTOs
            var courseDtos = courses.Select(MapToDto).ToList();
            Console.WriteLine($"Mapped {courseDtos.Count} course DTOs");

            return (courseDtos, totalCount);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetAllCoursesAsync: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    public async Task<CourseDto?> GetCourseByIdAsync(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Category)
            .Include(c => c.CourseContents)
            .FirstOrDefaultAsync(c => c.Id == id);

        return course != null ? MapToDto(course) : null;
    }

    public async Task<CourseDto> CreateCourseAsync(CreateCourseDto dto)
    {
        Console.WriteLine($"Creating course with rating: {dto.Rating}"); // Debug log
        
        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            Certification = dto.Certification,
            Level = dto.Level,
            Price = dto.Price,
            ImageUrl = dto.ImageUrl,
            VideoUrl = dto.VideoUrl,
            DurationHours = dto.DurationHours,
            InstructorId = dto.InstructorId,
            CategoryId = dto.CategoryId,
            Rating = dto.Rating,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true,
            IsPublished = true
        };

        Console.WriteLine($"Course entity rating: {course.Rating}"); // Debug log

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        // Reload with includes
        var createdCourse = await _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Category)
            .Include(c => c.CourseContents)
            .FirstAsync(c => c.Id == course.Id);

        return MapToDto(createdCourse);
    }

    public async Task<CourseDto> UpdateCourseAsync(int id, UpdateCourseDto dto)
    {
        Console.WriteLine($"Updating course {id} with rating: {dto.Rating}"); // Debug log
        
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
            throw new ArgumentException("Course not found");

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.Certification = dto.Certification;
        course.Level = dto.Level;
        course.Price = dto.Price;
        course.ImageUrl = dto.ImageUrl;
        course.VideoUrl = dto.VideoUrl;
        course.DurationHours = dto.DurationHours;
        course.InstructorId = dto.InstructorId;
        course.CategoryId = dto.CategoryId;
        course.Rating = dto.Rating;
        course.IsActive = dto.IsActive;
        course.IsPublished = dto.IsPublished;
        course.UpdatedAt = DateTime.UtcNow;

        Console.WriteLine($"Updated course entity rating: {course.Rating}"); // Debug log

        await _context.SaveChangesAsync();

        // Reload with includes
        var updatedCourse = await _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Category)
            .Include(c => c.CourseContents)
            .FirstAsync(c => c.Id == course.Id);

        return MapToDto(updatedCourse);
    }

    public async Task<bool> DeleteCourseAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return false;

        // Soft delete
        course.IsActive = false;
        course.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CourseExistsAsync(int id)
    {
        return await _context.Courses.AnyAsync(c => c.Id == id);
    }

    public async Task<(IEnumerable<CourseDto> Courses, int TotalCount)> SearchCoursesAsync(CourseSearchDto searchDto)
    {
        var query = _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Category)
            .Include(c => c.CourseContents)
            .Where(c => c.IsActive);

        // Apply filters
        if (!string.IsNullOrEmpty(searchDto.SearchTerm))
        {
            query = query.Where(c => c.Title.Contains(searchDto.SearchTerm) ||
                                   c.Description!.Contains(searchDto.SearchTerm));
        }

        if (!string.IsNullOrEmpty(searchDto.Level))
        {
            query = query.Where(c => c.Level == searchDto.Level);
        }

        if (searchDto.CategoryId.HasValue)
        {
            query = query.Where(c => c.CategoryId == searchDto.CategoryId.Value);
        }

        if (searchDto.InstructorId.HasValue)
        {
            query = query.Where(c => c.InstructorId == searchDto.InstructorId.Value);
        }

        if (searchDto.MinPrice.HasValue)
        {
            query = query.Where(c => c.Price >= searchDto.MinPrice.Value);
        }

        if (searchDto.MaxPrice.HasValue)
        {
            query = query.Where(c => c.Price <= searchDto.MaxPrice.Value);
        }

        if (searchDto.IsPublished.HasValue)
        {
            query = query.Where(c => c.IsPublished == searchDto.IsPublished.Value);
        }

        // Apply sorting
        var baseQuery = searchDto.SortBy.ToLower() switch
        {
            "title" => searchDto.SortDirection == "asc" ? query.OrderBy(c => c.Title) : query.OrderByDescending(c => c.Title),
            "price" => searchDto.SortDirection == "asc" ? query.OrderBy(c => c.Price) : query.OrderByDescending(c => c.Price),
            "rating" => searchDto.SortDirection == "asc" ? query.OrderBy(c => c.Rating) : query.OrderByDescending(c => c.Rating),
            "enrollmentcount" => searchDto.SortDirection == "asc" ? query.OrderBy(c => c.EnrollmentCount) : query.OrderByDescending(c => c.EnrollmentCount),
            _ => searchDto.SortDirection == "asc" ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt)
        };

        // Separate queries to avoid EF context issues
        var totalCount = await baseQuery.CountAsync();

        // Apply pagination
        var courses = await baseQuery
            .Skip((searchDto.Page - 1) * searchDto.PageSize)
            .Take(searchDto.PageSize)
            .ToListAsync();

        return (courses.Select(MapToDto), totalCount);
    }

    public async Task<IEnumerable<CourseDto>> GetCoursesByInstructorAsync(int instructorId)
    {
        var courses = await _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Category)
            .Include(c => c.CourseContents)
            .Where(c => c.InstructorId == instructorId && c.IsActive)
            .ToListAsync();

        return courses.Select(MapToDto);
    }

    public async Task<IEnumerable<CourseDto>> GetCoursesByCategoryAsync(int categoryId)
    {
        var courses = await _context.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Category)
            .Include(c => c.CourseContents)
            .Where(c => c.CategoryId == categoryId && c.IsActive)
            .ToListAsync();

        return courses.Select(MapToDto);
    }

    private static CourseDto MapToDto(Course course)
    {
        try
        {
            Console.WriteLine($"Mapping course {course.Id} with rating: {course.Rating}");
            
            var dto = new CourseDto
            {
                Id = course.Id,
                Title = course.Title ?? string.Empty,
                Description = course.Description,
                Certification = course.Certification,
                Level = course.Level ?? "Beginner",
                Price = course.Price,
                ImageUrl = course.ImageUrl,
                VideoUrl = course.VideoUrl,
                DurationHours = course.DurationHours,
                EnrollmentCount = course.EnrollmentCount,
                Rating = course.Rating,
                RatingCount = course.RatingCount,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt,
                IsActive = course.IsActive,
                IsPublished = course.IsPublished,
                InstructorId = course.InstructorId,
                CategoryId = course.CategoryId,
                TotalLectures = course.CourseContents?.Where(cc => cc.IsActive).Sum(cc => cc.LecturesNumber) ?? 0
            };

            // Safely access navigation properties
            try
            {
                dto.InstructorName = course.Instructor?.FullName ?? "Unknown Instructor";
                Console.WriteLine($"Course {course.Id} instructor: {dto.InstructorName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error accessing instructor for course {course.Id}: {ex.Message}");
                dto.InstructorName = "Unknown Instructor";
            }

            try
            {
                dto.CategoryName = course.Category?.Name ?? "Unknown Category";
                Console.WriteLine($"Course {course.Id} category: {dto.CategoryName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error accessing category for course {course.Id}: {ex.Message}");
                dto.CategoryName = "Unknown Category";
            }

            return dto;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error mapping course {course.Id}: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }
}

