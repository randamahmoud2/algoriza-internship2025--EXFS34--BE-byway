using IntBroBack.Application.DTOs;

namespace IntBroBack.Application.Services;

public interface IUserEnrollmentService
{
    Task<IEnumerable<EnrollmentDto>> GetUserEnrollmentsAsync(string userId);
    Task<IEnumerable<EnrollmentDto>> EnrollUserInCoursesAsync(string userId, IEnumerable<int> courseIds);
}



