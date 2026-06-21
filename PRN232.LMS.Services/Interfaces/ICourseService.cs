using PRN232.LMS.Services.Models;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ICourseService
    {
        Task<PagedResult<object>> GetAllAsync(string? search = null, string? sort = null, int page = 1, int pageSize = 10, string? fields = null, string? expand = null);

        Task<List<CourseModel>> GetAllSimpleAsync();

        Task<CourseModel?> GetByIdAsync(int id, string? expand = null);

        Task<List<EnrollmentModel>> GetEnrollmentsAsync(int courseId, string? expand = null);

        Task<EnrollmentModel?> EnrollStudentAsync(int courseId, int studentId, string? status = null);

        Task<CourseModel> CreateAsync(string courseName, int? semesterId);

        Task<CourseModel?> UpdateAsync(int id, string courseName, int? semesterId);

        Task<bool> DeleteAsync(int id);
    }
}
