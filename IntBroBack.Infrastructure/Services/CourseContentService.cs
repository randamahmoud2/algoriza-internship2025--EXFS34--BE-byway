using IntBroBack.Application.DTOs;
using IntBroBack.Application.Services;
using IntBroBack.Domain.Entities;
using IntBroBack.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IntBroBack.Infrastructure.Services;

public class CourseContentService : ICourseContentService
{
    private readonly AppDbContext _context;

    public CourseContentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CourseContentDto>> GetCourseContentsByCourseIdAsync(int courseId)
    {
        var contents = await _context.CourseContents
            .Where(cc => cc.CourseId == courseId && cc.IsActive)
            .OrderBy(cc => cc.CreatedAt)
            .ToListAsync();

        return contents.Select(MapToDto);
    }

    public async Task<CourseContentDto> CreateCourseContentAsync(CreateCourseContentDto dto)
    {
        var content = new CourseContent
        {
            Name = dto.Name,
            LecturesNumber = dto.LecturesNumber,
            TimeMinutes = dto.TimeMinutes,
            CourseId = dto.CourseId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.CourseContents.Add(content);
        await _context.SaveChangesAsync();

        return MapToDto(content);
    }

    public async Task<CourseContentDto> UpdateCourseContentAsync(int id, CreateCourseContentDto dto)
    {
        var content = await _context.CourseContents.FindAsync(id);
        if (content == null)
            throw new ArgumentException("Course content not found");

        content.Name = dto.Name;
        content.LecturesNumber = dto.LecturesNumber;
        content.TimeMinutes = dto.TimeMinutes;
        content.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(content);
    }

    public async Task<bool> DeleteCourseContentAsync(int id)
    {
        var content = await _context.CourseContents.FindAsync(id);
        if (content == null) return false;

        // Soft delete
        content.IsActive = false;
        content.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }

    private static CourseContentDto MapToDto(CourseContent content)
    {
        return new CourseContentDto
        {
            Id = content.Id,
            Name = content.Name,
            LecturesNumber = content.LecturesNumber,
            TimeMinutes = content.TimeMinutes,
            CreatedAt = content.CreatedAt,
            IsActive = content.IsActive,
            CourseId = content.CourseId
        };
    }
}
