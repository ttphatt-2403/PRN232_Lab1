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
    [Route("api/v{version:apiVersion}/semesters")]
    [ApiController]
    public class SemestersController : ControllerBase
    {
        private readonly ISemesterService _service;

        public SemestersController(ISemesterService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all semesters
        /// </summary>
        /// <returns>List of semesters</returns>
        /// <response code="200">Returns list of semesters</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = data.Select(semester => semester.ToResponse()).ToList()
            });
        }

        /// <summary>
        /// Get semester by ID
        /// </summary>
        /// <param name="id">Semester ID</param>
        /// <returns>Semester details</returns>
        /// <response code="200">Returns the semester</response>
        /// <response code="404">Semester not found</response>
        [HttpGet("{id:int}", Name = "GetSemesterById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid semester ID",
                    Errors = new { id = "ID must be greater than 0" }
                });
            }

            var semester = await _service.GetByIdAsync(id);

            if (semester == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Semester not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = semester.ToResponse()
            });
        }

        /// <summary>
        /// Create a new semester
        /// </summary>
        /// <param name="request">Semester creation data</param>
        /// <returns>Created semester</returns>
        /// <response code="201">Semester created successfully</response>
        /// <response code="400">Invalid request data</response>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateSemesterRequest request)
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

            var semester = await _service.CreateAsync(request.SemesterName, request.StartDate, request.EndDate);

            return CreatedAtRoute("GetSemesterById", new { id = semester.SemesterId, version = "1" }, new ApiResponse<object>
            {
                Success = true,
                Message = "Semester created successfully",
                Data = semester.ToResponse()
            });
        }

        /// <summary>
        /// Update an existing semester
        /// </summary>
        /// <param name="id">Semester ID</param>
        /// <param name="request">Update data</param>
        /// <returns>Updated semester</returns>
        /// <response code="200">Semester updated successfully</response>
        /// <response code="400">Invalid request data</response>
        /// <response code="404">Semester not found</response>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateSemesterRequest request)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid semester ID",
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

            var semester = await _service.UpdateAsync(id, request.SemesterName, request.StartDate, request.EndDate);

            if (semester == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Semester not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Semester updated successfully",
                Data = semester.ToResponse()
            });
        }

        /// <summary>
        /// Delete a semester
        /// </summary>
        /// <param name="id">Semester ID</param>
        /// <returns>No content</returns>
        /// <response code="204">Semester deleted successfully</response>
        /// <response code="404">Semester not found</response>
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
                    Message = "Invalid semester ID",
                    Errors = new { id = "ID must be greater than 0" }
                });
            }

            var result = await _service.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Semester not found",
                    Data = null
                });
            }

            return NoContent();
        }
    }
}
