using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherPlatform.Application.DTOs.Students;
using TeacherPlatform.Application.Interfaces.Services;

namespace TeacherPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentRegistrationController : ControllerBase
    {
        private readonly IStudentRegistrationService _service;

        public StudentRegistrationController(IStudentRegistrationService service)
        {
            _service = service;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create(CreateRegistrationRequestDto dto)
        {
            var id = await _service.CreateRequestAsync(dto);
            return CreatedAtAction(nameof(Create), new { id }, new { id });
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetPending()
        {
            var result = await _service.GetPendingRequestsAsync();
            return Ok(result);
        }

        [HttpPut("{id}/review")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Review(int id, ReviewRegistrationRequestDto dto)
        {
            await _service.ReviewRequestAsync(id, dto);
            return NoContent();
        }

        [HttpPost("manual")]
        [Authorize(Roles = "Teacher,Assistant")]
        public async Task<IActionResult> CreateManually(CreateStudentManuallyDto dto)
        {
            var studentId = await _service.CreateStudentManuallyAsync(dto);
            return CreatedAtAction(nameof(CreateManually), new { id = studentId }, new { id = studentId });
        }
    }
}