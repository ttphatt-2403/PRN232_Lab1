using System.Linq;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.UnitOfWork;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models;

namespace PRN232.LMS.Services.Services
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CourseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<object>> GetAllAsync(string? search = null, string? sort = null, int page = 1, int pageSize = 10, string? fields = null, string? expand = null)
        {
            var query = _unitOfWork.Courses.Query();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => EF.Functions.Like(((Course)x).CourseName, $"%{search}%"));
            }

            // Sorting
            if (!string.IsNullOrWhiteSpace(sort))
            {
                var desc = sort.StartsWith('-');
                var prop = desc ? sort.Substring(1) : sort;

                if (string.Equals(prop, "courseName", StringComparison.OrdinalIgnoreCase))
                {
                    query = desc ? query.OrderByDescending(x => ((Course)x).CourseName) : query.OrderBy(x => ((Course)x).CourseName);
                }
                else if (string.Equals(prop, "courseId", StringComparison.OrdinalIgnoreCase))
                {
                    query = desc ? query.OrderByDescending(x => ((Course)x).CourseId) : query.OrderBy(x => ((Course)x).CourseId);
                }
            }
            else
            {
                query = query.OrderBy(x => ((Course)x).CourseId);
            }

            var totalItems = await query.CountAsync();

            var skip = (page - 1) * pageSize;

            var pageItems = await query.Skip(skip).Take(pageSize).ToListAsync();

            var models = pageItems.Select(x => new CourseModel
            {
                CourseId = ((Course)x).CourseId,
                CourseName = ((Course)x).CourseName,
                SemesterId = ((Course)x).SemesterId
            }).ToList();

            // Fields selection (shape results)
            List<object> shapedItems;
            if (!string.IsNullOrWhiteSpace(fields))
            {
                var fieldList = fields.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(f => f.Trim()).ToList();
                shapedItems = models.Select(m =>
                {
                    var exp = new System.Dynamic.ExpandoObject() as IDictionary<string, object?>;
                    foreach (var f in fieldList)
                    {
                        var prop = typeof(CourseModel).GetProperty(f, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                        if (prop != null)
                        {
                            exp[prop.Name] = prop.GetValue(m);
                        }
                    }
                    return (object)exp;
                }).ToList();
            }
            else
            {
                shapedItems = models.Cast<object>().ToList();
            }

            var result = new PagedResult<object>
            {
                Items = shapedItems,
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };

            return result;
        }

        public async Task<CourseModel?> GetByIdAsync(int id, string? expand = null)
        {
            if (!string.IsNullOrWhiteSpace(expand))
            {
                // if caller asks for related data, use repository detail method
                var courseDetail = await _unitOfWork.Courses.GetCourseDetailAsync(id);

                if (courseDetail == null)
                    return null;

                var model = new CourseModel
                {
                    CourseId = courseDetail.CourseId,
                    CourseName = courseDetail.CourseName,
                    SemesterId = courseDetail.SemesterId,
                    EnrollmentCount = courseDetail.Enrollments?.Count ?? 0
                };

                if (expand.Split(',').Select(s => s.Trim()).Any(e => string.Equals(e, "semester", StringComparison.OrdinalIgnoreCase)))
                {
                    if (courseDetail.Semester != null)
                    {
                        model.Semester = new SemesterModel
                        {
                            SemesterId = courseDetail.Semester.SemesterId,
                            SemesterName = courseDetail.Semester.SemesterName,
                            StartDate = courseDetail.Semester.StartDate,
                            EndDate = courseDetail.Semester.EndDate
                        };
                    }
                }

                return model;
            }

            // default: do not include related data
            var course = await _unitOfWork.Courses.GetByIdAsync(id);

            if (course == null)
                return null;

            return new CourseModel
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                SemesterId = course.SemesterId
            };
        }

        public async Task<List<EnrollmentModel>> GetEnrollmentsAsync(int courseId, string? expand = null)
        {
            var enrollments = await _unitOfWork.Enrollments.GetByCourseIdAsync(courseId);

            var includeStudent = !string.IsNullOrWhiteSpace(expand) && expand.Split(',').Select(s => s.Trim()).Any(e => string.Equals(e, "student", StringComparison.OrdinalIgnoreCase));

            return enrollments.Select(e => new EnrollmentModel
            {
                EnrollmentId = e.EnrollmentId,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                EnrollDate = e.EnrollDate,
                Status = e.Status,
                Student = includeStudent && e.Student != null ? new StudentModel
                {
                    StudentId = e.Student.StudentId,
                    FullName = e.Student.FullName,
                    Email = e.Student.Email,
                    DateOfBirth = e.Student.DateOfBirth
                } : null
            }).ToList();
        }

        public async Task<List<CourseModel>> GetAllSimpleAsync()
        {
            var courses = await _unitOfWork.Courses.GetAllAsync();

            return courses.Select(x => new CourseModel
            {
                CourseId = x.CourseId,
                CourseName = x.CourseName,
                SemesterId = x.SemesterId
            }).ToList();
        }

        public async Task<EnrollmentModel?> EnrollStudentAsync(int courseId, int studentId, string? status = null)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null) return null;

            var student = await _unitOfWork.Students.GetByIdAsync(studentId);
            if (student == null) return null;

            var enrollment = new Enrollment
            {
                CourseId = courseId,
                StudentId = studentId,
                EnrollDate = DateTime.UtcNow,
                Status = status ?? "Active"
            };

            await _unitOfWork.Enrollments.InsertAsync(enrollment);
            await _unitOfWork.SaveChangesAsync();

            return new EnrollmentModel
            {
                EnrollmentId = enrollment.EnrollmentId,
                CourseId = enrollment.CourseId,
                StudentId = enrollment.StudentId,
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

        public async Task<CourseModel> CreateAsync(string courseName, int? semesterId)
        {
            var course = new Course
            {
                CourseName = courseName,
                SemesterId = semesterId
            };

            await _unitOfWork.Courses.InsertAsync(course);
            await _unitOfWork.SaveChangesAsync();

            return new CourseModel
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                SemesterId = course.SemesterId
            };
        }

        public async Task<CourseModel?> UpdateAsync(int id, string courseName, int? semesterId)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(id);

            if (course == null)
                return null;

            course.CourseName = courseName;
            course.SemesterId = semesterId;

            _unitOfWork.Courses.Update(course);
            await _unitOfWork.SaveChangesAsync();

            return new CourseModel
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                SemesterId = course.SemesterId
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(id);

            if (course == null)
                return false;

            _unitOfWork.Courses.Delete(course);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
