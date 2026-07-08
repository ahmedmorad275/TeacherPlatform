using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherPlatform.Application.DTOs.Scheduling;
using TeacherPlatform.Application.Interfaces.Services;

namespace TeacherPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SessionController : ControllerBase
    {
        private readonly ISessionService _service;

        public SessionController(ISessionService service)
        {
            _service = service;
        }

        [HttpPost("manual")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> CreateManual(CreateManualSessionDto dto)
        {
            var id = await _service.CreateManualSessionAsync(dto);
            return CreatedAtAction(nameof(GetByRange), new { groupId = dto.GroupId }, new { id });
        }

        [HttpGet("group/{groupId}")]
        public async Task<IActionResult> GetByRange(int groupId, [FromQuery] DateOnly from, [FromQuery] DateOnly to)
        {
            var result = await _service.GetByGroupAndDateRangeAsync(groupId, from, to);
            return Ok(result);
        }

        [HttpPut("{id}/cancel")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Cancel(int id)
        {
            await _service.CancelSessionAsync(id);
            return NoContent();
        }
    }
}