using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Common;
using PRN232.LMS.API.Requests;
using PRN232.LMS.API.Responses;
using PRN232.LMS.Services.Interfaces;

namespace PRN232.LMS.API.Controllers.V2
{
    [ApiVersion("2.0")]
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
        /// Get students using the version 2 response contract.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] StudentQueryRequest request,
            [FromHeader(Name = "X-Request-Id")] string? requestId)
        {
            var result = await _service.GetPagedAsync(
                request.Search,
                request.SortBy,
                request.Desc,
                request.Page,
                request.PageSize);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = result.Items.Select(student => student.ToResponse()).ToList(),
                Metadata = new Dictionary<string, object?>
                {
                    ["apiVersion"] = "2.0",
                    ["requestId"] = requestId,
                    ["page"] = result.Page,
                    ["pageSize"] = result.PageSize,
                    ["totalItems"] = result.TotalItems,
                    ["totalPages"] = result.TotalPages,
                    ["generatedAtUtc"] = DateTime.UtcNow
                }
            });
        }

        /// <summary>
        /// Get a student by ID using API version 2.
        /// </summary>
        [HttpGet("{id:int}", Name = "GetStudentByIdV2")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var student = await _service.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Student not found"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Success",
                Data = student.ToResponse(),
                Metadata = new Dictionary<string, object?>
                {
                    ["apiVersion"] = "2.0"
                }
            });
        }
    }
}
