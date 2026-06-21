using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using PRN232.LMS.API.Common;
using PRN232.LMS.API.Requests;
using PRN232.LMS.API.Responses;
using PRN232.LMS.Services.Interfaces;

namespace PRN232.LMS.API.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/students")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service)
        { 
            _service = service;
        }

        /// <summary>
        /// Get all students
        /// </summary>
        /// <returns>List of students</returns>
        /// <response code="200">Returns list of students</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] StudentQueryRequest request,
            [FromHeader(Name = "X-Request-Id")] string? requestId)
        {
            var data = await _service.GetPagedAsync(
                request.Search,
                request.SortBy,
                request.Desc,
                request.Page,
                request.PageSize);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = data.Items.Select(student => student.ToResponse()).ToList(),
                Metadata = new
                {
                    requestId,
                    data.Page,
                    data.PageSize,
                    data.TotalItems,
                    data.TotalPages
                }
            });
        }

        /// <summary>
        /// Get student by ID
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <returns>Student details</returns>
        /// <response code="200">Returns the student</response>
        /// <response code="404">Student not found</response>
        [HttpGet("{id:int}", Name = "GetStudentById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid student ID",
                    Errors = new { id = "ID must be greater than 0" }
                });
            }

            var student = await _service.GetByIdAsync(id);

            if (student == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Student not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = student.ToResponse()
            });
        }

        /// <summary>
        /// Create a new student
        /// </summary>
        /// <param name="request">Student creation data</param>
        /// <returns>Created student</returns>
        /// <response code="201">Student created successfully</response>
        /// <response code="400">Invalid request data</response>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateStudentRequest request)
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

            var student = await _service.CreateAsync(request.FullName, request.Email, request.DateOfBirth);

            return CreatedAtRoute("GetStudentById", new { id = student.StudentId, version = "1" }, new ApiResponse<object>
            {
                Success = true,
                Message = "Student created successfully",
                Data = student.ToResponse()
            });
        }

        /// <summary>
        /// Update an existing student
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <param name="request">Update data</param>
        /// <returns>Updated student</returns>
        /// <response code="200">Student updated successfully</response>
        /// <response code="400">Invalid request data</response>
        /// <response code="404">Student not found</response>
        [HttpPut("{id:int}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateStudentRequest request)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid student ID",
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

            var student = await _service.UpdateAsync(id, request.FullName, request.Email, request.DateOfBirth);

            if (student == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Student not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Student updated successfully",
                Data = student.ToResponse()
            });
        }

        /// <summary>
        /// Delete a student
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <returns>No content</returns>
        /// <response code="204">Student deleted successfully</response>
        /// <response code="404">Student not found</response>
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
                    Message = "Invalid student ID",
                    Errors = new { id = "ID must be greater than 0" }
                });
            }

            var result = await _service.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Student not found",
                    Data = null
                });
            }

            return NoContent();
        }

        [HttpGet("{id:int}/enrollments")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEnrollments([FromRoute] int id)
        {
            var data = await _service.GetEnrollmentsAsync(id);
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = data.Select(enrollment => enrollment.ToResponse()).ToList()
            });
        }

        [HttpPost("{studentId:int}/courses/{courseId:int}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EnrollInCourse([FromRoute] int studentId, [FromRoute] int courseId)
        {
            var data = await _service.EnrollInCourseAsync(studentId, courseId);
            if (data == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Student or course not found"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Student enrolled successfully",
                Data = data.ToResponse()
            });
        }
    }
}
