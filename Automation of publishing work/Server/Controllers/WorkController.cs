using Automation_of_publishing_work.Server.Services;
using Automation_of_publishing_work.Server.DTO.Work;
using Microsoft.AspNetCore.Mvc;

namespace Automation_of_publishing_work.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkController : ControllerBase
    {
        private readonly WorkService workService;

        public WorkController(WorkService workService)
        {
            this.workService = workService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await workService.GetAllWithAuthorsAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var work = await workService.GetByIdAsync(id);
            return work == null ? NotFound() : Ok(work);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromForm] WorkUploadDto dto)
        {
            var created = await workService.AddAsync(dto);
            return Ok(created);
        }

        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(int id, [FromBody] ApproveWorkDto dto)
        {
            var ok = await workService.ApproveAsync(id, dto);
            return ok ? Ok() : NotFound();
        }

        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(int id, [FromBody] RejectWorkDto dto)
        {
            var ok = await workService.RejectAsync(id, dto.Reason);
            return ok ? Ok() : NotFound();
        }
    }
}
