using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Common;
using PRN232.LMS.API.Requests;
using PRN232.LMS.API.Responses;
using PRN232.LMS.Services.Interfaces;

namespace PRN232.LMS.API.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/courses")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;

        public CoursesController(ICourseService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all courses
        /// </summary>
        /// <returns>List of courses</returns>
        /// <response code="200">Returns list of courses</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? sort, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? fields = null, [FromQuery] string? expand = null)
        {
            var result = await _service.GetAllAsync(search, sort, page, pageSize, fields, expand);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = result.Items,
                Metadata = new
                {
                    page = result.Page,
                    pageSize = result.PageSize,
                    totalItems = result.TotalItems,
                    totalPages = result.TotalPages
                }
            });
        }

        /// <summary>
        /// Get all courses (no paging, no sorting) - returns the full list
        /// </summary>
        [HttpGet("all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllSimple()
        {
            var courses = await _service.GetAllSimpleAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = courses.Select(course => course.ToResponse()).ToList()
            });
        }

        /// <summary>
        /// Get course by ID
        /// </summary>
        /// <param name="id">Course ID</param>
        /// <param name="expand">Related resources to include</param>
        /// <returns>Course details</returns>
        /// <response code="200">Returns the course</response>
        /// <response code="404">Course not found</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery] string? expand = null)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid course ID",
                    Errors = new { id = "ID must be greater than 0" }
                });
            }

            var course = await _service.GetByIdAsync(id, expand);

            if (course == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Course not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = course.ToResponse()
            });
        }

        /// <summary>
        /// Create a new course
        /// </summary>
        /// <param name="request">Course creation data</param>
        /// <returns>Created course</returns>
        /// <response code="201">Course created successfully</response>
        /// <response code="400">Invalid request data</response>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateCourseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid request data",
                    Errors = ModelState.Values.SelectMany(v => v.Errors)
                });
            }

            var course = await _service.CreateAsync(request.CourseName, request.SemesterId);

            return CreatedAtAction(nameof(GetById), new { id = course.CourseId }, new ApiResponse<object>
            {
                Success = true,
                Message = "Course created successfully",
                Data = course.ToResponse()
            });
        }

        /// <summary>
        /// Update an existing course
        /// </summary>
        /// <param name="id">Course ID</param>
        /// <param name="request">Update data</param>
        /// <returns>Updated course</returns>
        /// <response code="200">Course updated successfully</response>
        /// <response code="400">Invalid request data</response>
        /// <response code="404">Course not found</response>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateCourseRequest request)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid course ID",
                    Errors = new { id = "ID must be greater than 0" }
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid request data",
                    Errors = ModelState.Values.SelectMany(v => v.Errors)
                });
            }

            var course = await _service.UpdateAsync(id, request.CourseName, request.SemesterId);

            if (course == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Course not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Course updated successfully",
                Data = course.ToResponse()
            });
        }

        /// <summary>
        /// Delete a course
        /// </summary>
        /// <param name="id">Course ID</param>
        /// <returns>No content</returns>
        /// <response code="204">Course deleted successfully</response>
        /// <response code="404">Course not found</response>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid course ID",
                    Errors = new { id = "ID must be greater than 0" }
                });
            }

            var result = await _service.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Course not found",
                    Data = null
                });
            }

            return NoContent();
        }

        /// <summary>
        /// Get enrollments for a course
        /// </summary>
        [HttpGet("{id:int}/enrollments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEnrollments([FromRoute] int id, [FromQuery] string? expand = null)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid course ID",
                    Errors = new { id = "ID must be greater than 0" }
                });
            }

            var course = await _service.GetByIdAsync(id);
            if (course == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Course not found",
                    Data = null
                });
            }

            var enrollments = await _service.GetEnrollmentsAsync(id, expand);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = enrollments.Select(enrollment => enrollment.ToResponse()).ToList()
            });
        }

        /// <summary>
        /// Get students enrolled in a course
        /// </summary>
        [HttpGet("{courseId:int}/students")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudents([FromRoute] int courseId)
        {
            var course = await _service.GetByIdAsync(courseId);
            if (course == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Course not found",
                    Data = null
                });
            }

            var enrollments = await _service.GetEnrollmentsAsync(courseId, "student");
            var students = enrollments
                .Where(e => e.Student != null)
                .Select(e => e.Student!.ToResponse())
                .ToList();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = students
            });
        }

        /// <summary>
        /// Enroll a student to a course
        /// </summary>
        [HttpPost("{id:int}/enrollments")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Enroll([FromRoute] int id, [FromBody] CreateEnrollmentRequest request)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid course ID",
                    Errors = new { id = "ID must be greater than 0" }
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid request data",
                    Errors = ModelState.Values.SelectMany(v => v.Errors)
                });
            }

            var course = await _service.GetByIdAsync(id);
            if (course == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Course not found",
                    Data = null
                });
            }

            var enrollment = await _service.EnrollStudentAsync(id, request.StudentId, request.Status);

            if (enrollment == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Student not found",
                    Data = null
                });
            }

            return CreatedAtAction(nameof(GetEnrollments), new { id = id }, new ApiResponse<object>
            {
                Success = true,
                Message = "Enrolled successfully",
                Data = enrollment.ToResponse()
            });
        }
    }
}
