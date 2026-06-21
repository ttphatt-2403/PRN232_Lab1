using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.UnitOfWork;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models;

namespace PRN232.LMS.Services.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SubjectService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<SubjectModel>> GetAllAsync()
        {
            var subjects = await _unitOfWork.Subjects.GetAllAsync();

            return subjects.Select(x => new SubjectModel
            {
                SubjectId = x.SubjectId,
                SubjectCode = x.SubjectCode,
                SubjectName = x.SubjectName,
                Credit = x.Credit
            }).ToList();
        }

        public async Task<SubjectModel?> GetByIdAsync(int id)
        {
            var subject = await _unitOfWork.Subjects.GetByIdAsync(id);

            if (subject == null)
                return null;

            return new SubjectModel
            {
                SubjectId = subject.SubjectId,
                SubjectCode = subject.SubjectCode,
                SubjectName = subject.SubjectName,
                Credit = subject.Credit
            };
        }

        public async Task<SubjectModel> CreateAsync(string subjectCode, string subjectName, int credit)
        {
            var subject = new Subject
            {
                SubjectCode = subjectCode,
                SubjectName = subjectName,
                Credit = credit
            };

            await _unitOfWork.Subjects.InsertAsync(subject);
            await _unitOfWork.SaveChangesAsync();

            return new SubjectModel
            {
                SubjectId = subject.SubjectId,
                SubjectCode = subject.SubjectCode,
                SubjectName = subject.SubjectName,
                Credit = subject.Credit
            };
        }

        public async Task<SubjectModel?> UpdateAsync(int id, string subjectCode, string subjectName, int credit)
        {
            var subject = await _unitOfWork.Subjects.GetByIdAsync(id);

            if (subject == null)
                return null;

            subject.SubjectCode = subjectCode;
            subject.SubjectName = subjectName;
            subject.Credit = credit;

            _unitOfWork.Subjects.Update(subject);
            await _unitOfWork.SaveChangesAsync();

            return new SubjectModel
            {
                SubjectId = subject.SubjectId,
                SubjectCode = subject.SubjectCode,
                SubjectName = subject.SubjectName,
                Credit = subject.Credit
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subject = await _unitOfWork.Subjects.GetByIdAsync(id);

            if (subject == null)
                return false;

            _unitOfWork.Subjects.Delete(subject);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
