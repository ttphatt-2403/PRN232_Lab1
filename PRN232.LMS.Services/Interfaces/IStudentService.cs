using PRN232.LMS.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Interfaces
{
    public interface IStudentService
    {
        Task<List<StudentModel>> GetAllAsync();

        Task<PagedResult<StudentModel>> GetPagedAsync(string? search, string? sortBy, bool desc, int page, int pageSize);

        Task<StudentModel?> GetByIdAsync(int id);

        Task<StudentModel> CreateAsync(string fullName, string email, DateTime dateOfBirth);

        Task<StudentModel?> UpdateAsync(int id, string fullName, string email, DateTime dateOfBirth);

        Task<bool> DeleteAsync(int id);

        Task<List<EnrollmentModel>> GetEnrollmentsAsync(int studentId);

        Task<EnrollmentModel?> EnrollInCourseAsync(int studentId, int courseId, string? status = null);
    }
}
