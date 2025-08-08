using CleanArch_WebAPI.Application.DTO;
using CleanArch_WebAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanArch_WebAPI.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserDto user)
        {
            var userId = await _userService.CreateUserAsync(user);
            return Ok(new { Id = userId });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }
    }
}
