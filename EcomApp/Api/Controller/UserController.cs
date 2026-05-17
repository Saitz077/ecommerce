using Entities.DTOs;
using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace EcomApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // Tüm kullanıcıları JSON olarak döner
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _userService.GetAllUsers(trackChanges: false);
            return Ok(users);
        }

        // Belirli bir kullanıcıyı JSON olarak döner
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = _userService.GetUserById(id, trackChanges: false);
            if (user == null)
                return NotFound(new { Message = "User not found" });

            return Ok(user);
        }

        // Yeni kullanıcı oluşturma işlemi
        [HttpPost]
        public IActionResult CreateUser([FromBody] UserDtoForCreation userDto, [FromQuery] string roleName)
        {
            if (userDto == null)
                return BadRequest("User data is required.");

            if (string.IsNullOrWhiteSpace(roleName))
                return BadRequest("Role name is required.");

            try
            {
                _userService.CreateUser(userDto, roleName);
                return Ok(new { Message = "User created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // Kullanıcı silme işlemi
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _userService.GetUserById(id, trackChanges: false);
            if (user == null)
                return NotFound(new { Message = "User not found" });

            _userService.DeleteUser(user);
            return Ok(new { Message = "User deleted successfully" });
        }
    }
}