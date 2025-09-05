using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineCourse.DTOs;
using OnlineCourse.Interface;
using OnlineCourse.Models;
using OnlineCourse.Repository;
using OnlineCourseConstants;

namespace OnlineCourse.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserRepository userRepository, IMapper mapper, ILogger<UserController> logger)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _logger = logger;
        }
        // Yêu cầu xác thực để truy cập endpoint này
        [HttpGet]
        [Authorize(Policy = Permissions.ViewUsers)]
        public async Task<ActionResult<ICollection<UserResponseDto>>> GetUsers()
        {

            var users = await _userRepository.GetAllUsers();
            _logger.LogInformation(users.ToString());
            return Ok(users);
        }


        [Authorize(Policy = Permissions.ViewUsers)]
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDto?>> GetUser(int id)
        {
            var user = await _userRepository.GetUser(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost]
        [Authorize(Policy = Permissions.CreateUsers)]
        public async Task<ActionResult<UserResponseDto?>> AddUser(UserRequestDto userdto)
        {
            var newUser = await _userRepository.AddUser(userdto);
            return CreatedAtAction(nameof(GetUser), new { id = newUser.UserId }, newUser);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.EditUsers)]
        public async Task<ActionResult<UserResponseDto?>> UpdateUser(int id, [FromBody] UserRequestDto userdto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var updatedUser = await _userRepository.UpdateUser(id, userdto);
            if (updatedUser == null)
                return NotFound();
            return Ok(updatedUser);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.DeleteUsers)]
        public async Task<IActionResult> DeleteUserById(int id)
        {
            var deleted = await _userRepository.DeleteUser(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

    }
}
