using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TeacherPlatform.Application.DTOs.Payments;
using TeacherPlatform.Application.Interfaces.Services;

namespace TeacherPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentController(IPaymentService service)
        {
            _service = service;
        }

        [HttpPost("generate-monthly-dues")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GenerateMonthlyDues(GenerateMonthlyDuesDto dto)
        {
            await _service.GenerateMonthlyDuesAsync(dto);
            return NoContent();
        }

        [HttpPost]
        [Authorize(Roles = "Teacher,Assistant")]
        public async Task<IActionResult> RecordPayment(RecordPaymentDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _service.RecordPaymentAsync(dto, userId);
            return NoContent();
        }

        [HttpGet]
        [Authorize(Roles = "Teacher,Assistant")]
        public async Task<IActionResult> GetFiltered([FromQuery] PaymentFilterDto filter)
        {
            var result = await _service.GetFilteredAsync(filter);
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