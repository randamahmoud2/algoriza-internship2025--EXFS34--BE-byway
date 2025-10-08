using IntBroBack.Application.DTOs;

namespace IntBroBack.Application.Services;

public interface IInstructorService
{
    Task<(IEnumerable<InstructorDto> Instructors, int TotalCount)> GetAllInstructorsAsync(int page = 1, int pageSize = 10, string? searchTerm = null);
    Task<InstructorDto?> GetInstructorByIdAsync(int id);
    Task<InstructorDto> CreateInstructorAsync(CreateInstructorDto dto);
    Task<InstructorDto> UpdateInstructorAsync(int id, UpdateInstructorDto dto);
    Task<bool> DeleteInstructorAsync(int id);
    Task<bool> InstructorExistsAsync(int id);
    Task<IEnumerable<InstructorDto>> SearchInstructorsAsync(string searchTerm);
}

