using PRN232.LMS.Services.Models;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ISubjectService
    {
        Task<List<SubjectModel>> GetAllAsync();

        Task<SubjectModel?> GetByIdAsync(int id);

        Task<SubjectModel> CreateAsync(string subjectCode, string subjectName, int credit);

        Task<SubjectModel?> UpdateAsync(int id, string subjectCode, string subjectName, int credit);

        Task<bool> DeleteAsync(int id);
    }
}
