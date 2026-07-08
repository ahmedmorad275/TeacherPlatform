// API/Controllers/AttendanceController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TeacherPlatform.Application.DTOs.Attendance;
using TeacherPlatform.Application.Interfaces.Services;

namespace TeacherPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _service;

        public AttendanceController(IAttendanceService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "Teacher,Assistant")]
        public async Task<IActionResult> Record(RecordAttendanceDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _service.RecordAsync(dto, userId);
            return NoContent();
        }

        [HttpGet("session/{sessionId}")]
        [Authorize(Roles = "Teacher,Assistant")]
        public async Task<IActionResult> GetBySession(int sessionId)
        {
            var result = await _service.GetBySessionAsync(sessionId);
            return Ok(result);
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetStudentHistory(int studentId)
        {
            var result = await _service.GetStudentHistoryAsync(studentId);
            return Ok(result);
        }
    }
}