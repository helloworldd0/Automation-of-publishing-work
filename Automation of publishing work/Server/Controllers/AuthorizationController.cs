using Automation_of_publishing_work.Server.Services;
using Automation_of_publishing_work.Server.DTO.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Automation_of_publishing_work.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorizationController : ControllerBase
    {
        private readonly AuthorizationService authorizationService;

        public AuthorizationController(AuthorizationService authorizationService)
        {
            this.authorizationService = authorizationService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var user = await authorizationService.RegisterAsync(dto.FirstName, dto.LastName, dto.Patronymic, dto.Login, dto.Password, dto.Role);
            if (user == null) return BadRequest("Логин уже занят");
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await authorizationService.LoginAsync(dto.Login, dto.Password);
            if (user == null) return Unauthorized();
            return Ok(new { message = "Успешный вход",
                userId = user.UserId,
                role = user.Role.ToString(),
                firstName = user.FirstName,
                lastName = user.LastName,
                patronymic = user.Patronymic,
                login = user.Login
            });
        }
    }
}