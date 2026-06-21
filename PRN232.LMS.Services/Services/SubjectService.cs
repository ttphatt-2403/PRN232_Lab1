using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.UnitOfWork;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models;

namespace PRN232.LMS.Services.Services
{
    public class SemesterService : ISemesterService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SemesterService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<SemesterModel>> GetAllAsync()
        {
            var semesters = await _unitOfWork.Semesters.GetAllAsync();

            return semesters.Select(x => new SemesterModel
            {
                SemesterId = x.SemesterId,
                SemesterName = x.SemesterName,
                StartDate = x.StartDate,
                EndDate = x.EndDate
            }).ToList();
        }

        public async Task<SemesterModel?> GetByIdAsync(int id)
        {
            var semester = await _unitOfWork.Semesters.GetByIdAsync(id);

            if (semester == null)
                return null;

            return new SemesterModel
            {
                SemesterId = semester.SemesterId,
                SemesterName = semester.SemesterName,
                StartDate = semester.StartDate,
                EndDate = semester.EndDate
            };
        }

        public async Task<SemesterModel> CreateAsync(string semesterName, DateTime startDate, DateTime endDate)
        {
            var semester = new Semester
            {
                SemesterName = semesterName,
                StartDate = startDate,
                EndDate = endDate
            };

            await _unitOfWork.Semesters.InsertAsync(semester);
            await _unitOfWork.SaveChangesAsync();

            return new SemesterModel
            {
                SemesterId = semester.SemesterId,
                SemesterName = semester.SemesterName,
                StartDate = semester.StartDate,
                EndDate = semester.EndDate
            };
        }

        public async Task<SemesterModel?> UpdateAsync(int id, string semesterName, DateTime startDate, DateTime endDate)
        {
            var semester = await _unitOfWork.Semesters.GetByIdAsync(id);

            if (semester == null)
                return null;

            semester.SemesterName = semesterName;
            semester.StartDate = startDate;
            semester.EndDate = endDate;

            _unitOfWork.Semesters.Update(semester);
            await _unitOfWork.SaveChangesAsync();

            return new SemesterModel
            {
                SemesterId = semester.SemesterId,
                SemesterName = semester.SemesterName,
                StartDate = semester.StartDate,
                EndDate = semester.EndDate
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var semester = await _unitOfWork.Semesters.GetByIdAsync(id);

            if (semester == null)
                return false;

            _unitOfWork.Semesters.Delete(semester);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
