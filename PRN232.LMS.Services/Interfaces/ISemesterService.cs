using PRN232.LMS.Services.Models;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ISemesterService
    {
        Task<List<SemesterModel>> GetAllAsync();

        Task<SemesterModel?> GetByIdAsync(int id);

        Task<SemesterModel> CreateAsync(string semesterName, DateTime startDate, DateTime endDate);

        Task<SemesterModel?> UpdateAsync(int id, string semesterName, DateTime startDate, DateTime endDate);

        Task<bool> DeleteAsync(int id);
    }
}
