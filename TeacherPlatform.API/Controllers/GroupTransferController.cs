using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TeacherPlatform.Application.DTOs.Students;
using TeacherPlatform.Application.Interfaces.Services;

namespace TeacherPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GroupTransferController : ControllerBase
    {
        private readonly IGroupTransferService _service;

        public GroupTransferController(IGroupTransferService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Create(CreateGroupTransferRequestDto dto)
        {
            var studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var id = await _service.CreateRequestAsync(studentId, dto);
            return CreatedAtAction(nameof(Create), new { id }, new { id });
        }

        [HttpPut("{id}/review")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Review(int id, [FromQuery] bool isApproved)
        {
            await _service.ReviewRequestAsync(id, isApproved);
            return NoContent();
        }
    }
}