using PRN232.LMS.Repositories.Entities;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.UnitOfWork;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StudentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<StudentModel>> GetAllAsync()
        {
            var students = await _unitOfWork
                .Students
                .GetAllAsync();

            return students.Select(x => new StudentModel
            {
                StudentId = x.StudentId,
                FullName = x.FullName,
                Email = x.Email,
                DateOfBirth = x.DateOfBirth
            }).ToList();
        }

        public async Task<PagedResult<StudentModel>> GetPagedAsync(string? search, string? sortBy, bool desc, int page, int pageSize)
        {
            var query = _unitOfWork.Students.Query();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s => s.FullName.Contains(search) || s.Email.Contains(search));
            }

            query = sortBy?.ToLowerInvariant() switch
            {
                "fullname" => desc ? query.OrderByDescending(s => s.FullName) : query.OrderBy(s => s.FullName),
                "email" => desc ? query.OrderByDescending(s => s.Email) : query.OrderBy(s => s.Email),
                _ => desc ? query.OrderByDescending(s => s.StudentId) : query.OrderBy(s => s.StudentId)
            };

            var totalItems = await query.CountAsync();
            var students = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new StudentModel
                {
                    StudentId = s.StudentId,
                    FullName = s.FullName,
                    Email = s.Email,
                    DateOfBirth = s.DateOfBirth
                })
                .ToListAsync();

            return new PagedResult<StudentModel>
            {
                Items = students,
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };
        }

        public async Task<StudentModel?> GetByIdAsync(int id)
        {
            var student = await _unitOfWork
                .Students
                .GetByIdAsync(id);

            if (student == null)
                return null;

            return new StudentModel
            {
                StudentId = student.StudentId,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth
            };
        }

        public async Task<StudentModel> CreateAsync(string fullName, string email, DateTime dateOfBirth)
        {
            var student = new Student
            {
                FullName = fullName,
                Email = email,
                DateOfBirth = dateOfBirth
            };

            await _unitOfWork.Students.InsertAsync(student);
            await _unitOfWork.SaveChangesAsync();

            return new StudentModel
            {
                StudentId = student.StudentId,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth
            };
        }

        public async Task<StudentModel?> UpdateAsync(int id, string fullName, string email, DateTime dateOfBirth)
        {
            var student = await _unitOfWork
                .Students
                .GetByIdAsync(id);

            if (student == null)
                return null;

            student.FullName = fullName;
            student.Email = email;
            student.DateOfBirth = dateOfBirth;

            _unitOfWork.Students.Update(student);
            await _unitOfWork.SaveChangesAsync();

            return new StudentModel
            {
                StudentId = student.StudentId,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _unitOfWork
                .Students
                .GetByIdAsync(id);

            if (student == null)
                return false;

            _unitOfWork.Students.Delete(student);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<List<EnrollmentModel>> GetEnrollmentsAsync(int studentId)
        {
            var enrollments = await _unitOfWork.Enrollments.GetByStudentIdAsync(studentId);

            return enrollments.Select(e => new EnrollmentModel
            {
                EnrollmentId = e.EnrollmentId,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                EnrollDate = e.EnrollDate,
                Status = e.Status,
                Student = null
            }).ToList();
        }

        public async Task<EnrollmentModel?> EnrollInCourseAsync(int studentId, int courseId, string? status = null)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(studentId);
            if (student == null) return null;

            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null) return null;

            // prevent duplicate enrollment
            var existing = (await _unitOfWork.Enrollments.Query().Where(e => e.StudentId == studentId && e.CourseId == courseId).ToListAsync()).FirstOrDefault();
            if (existing != null)
            {
                return new EnrollmentModel
                {
                    EnrollmentId = existing.EnrollmentId,
                    StudentId = existing.StudentId,
                    CourseId = existing.CourseId,
                    EnrollDate = existing.EnrollDate,
                    Status = existing.Status,
                    Student = new StudentModel
                    {
                        StudentId = student.StudentId,
                        FullName = student.FullName,
                        Email = student.Email,
                        DateOfBirth = student.DateOfBirth
                    }
                };
            }

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollDate = DateTime.UtcNow,
                Status = status ?? "Active"
            };

            await _unitOfWork.Enrollments.InsertAsync(enrollment);
            await _unitOfWork.SaveChangesAsync();

            return new EnrollmentModel
            {
                EnrollmentId = enrollment.EnrollmentId,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate,
                Status = enrollment.Status,
                Student = new StudentModel
                {
                    StudentId = student.StudentId,
                    FullName = student.FullName,
                    Email = student.Email,
                    DateOfBirth = student.DateOfBirth
                }
            };
        }
    }
}
