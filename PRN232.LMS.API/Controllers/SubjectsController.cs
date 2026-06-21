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
    [Route("api/v{version:apiVersion}/subjects")]
    [ApiController]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectService _service;

        public SubjectsController(ISubjectService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all subjects
        /// </summary>
        /// <returns>List of subjects</returns>
        /// <response code="200">Returns list of subjects</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = data.Select(subject => subject.ToResponse()).ToList()
            });
        }

        /// <summary>
        /// Get subject by ID
        /// </summary>
        /// <param name="id">Subject ID</param>
        /// <returns>Subject details</returns>
        /// <response code="200">Returns the subject</response>
        /// <response code="404">Subject not found</response>
        [HttpGet("{id:int}", Name = "GetSubjectById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid subject ID",
                    Errors = new { id = "ID must be greater than 0" }
                });
            }

            var subject = await _service.GetByIdAsync(id);

            if (subject == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Subject not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = subject.ToResponse()
            });
        }

        /// <summary>
        /// Create a new subject
        /// </summary>
        /// <param name="request">Subject creation data</param>
        /// <returns>Created subject</returns>
        /// <response code="201">Subject created successfully</response>
        /// <response code="400">Invalid request data</response>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateSubjectRequest request)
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

            var subject = await _service.CreateAsync(request.SubjectCode, request.SubjectName, request.Credit);

            return CreatedAtRoute("GetSubjectById", new { id = subject.SubjectId, version = "1" }, new ApiResponse<object>
            {
                Success = true,
                Message = "Subject created successfully",
                Data = subject.ToResponse()
            });
        }

        /// <summary>
        /// Update an existing subject
        /// </summary>
        /// <param name="id">Subject ID</param>
        /// <param name="request">Update data</param>
        /// <returns>Updated subject</returns>
        /// <response code="200">Subject updated successfully</response>
        /// <response code="400">Invalid request data</response>
        /// <response code="404">Subject not found</response>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateSubjectRequest request)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid subject ID",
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

            var subject = await _service.UpdateAsync(id, request.SubjectCode, request.SubjectName, request.Credit);

            if (subject == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Subject not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Subject updated successfully",
                Data = subject.ToResponse()
            });
        }

        /// <summary>
        /// Delete a subject
        /// </summary>
        /// <param name="id">Subject ID</param>
        /// <returns>No content</returns>
        /// <response code="204">Subject deleted successfully</response>
        /// <response code="404">Subject not found</response>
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
                    Message = "Invalid subject ID",
                    Errors = new { id = "ID must be greater than 0" }
                });
            }

            var result = await _service.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Subject not found",
                    Data = null
                });
            }

            return NoContent();
        }
    }
}
