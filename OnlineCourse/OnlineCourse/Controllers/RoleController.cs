using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineCourse.DTOs;
using OnlineCourse.Interface;
using OnlineCourse.Models;
using OnlineCourseConstants;

namespace OnlineCourse.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoleController : Controller
    {
        private readonly IRoleRepository _roleRepository;
        public RoleController(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }
        [HttpGet]
        [Authorize(Policy = Permissions.ViewRoles)]

        public async Task<ActionResult<ICollection<Role>>> GetAllRoles()
        {
            var roles = await _roleRepository.GetAllRoles();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.ViewRoles)]
        public async Task<ActionResult<Role?>> GetRole(int id)
        {
            var role = await _roleRepository.GetRole(id);
            if (role == null)
                return NotFound();
            return Ok(role);
        }

        [HttpPost]
        [Authorize(Policy = Permissions.CreateRoles)]
        public async Task<ActionResult<Role?>> AddRole([FromBody]string roleName)
        {
            var newRole = await _roleRepository.AddRole(roleName);
            return CreatedAtAction(nameof(GetRole), new { id = newRole.RoleId }, newRole);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.CreateRoles)]
        public async Task<ActionResult<Role?>> UpdateRole(int id, [FromBody] string roleName)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var updatedRole = await _roleRepository.UpdateRole(id, roleName);
            if (updatedRole == null)
                return NotFound();
            return Ok(updatedRole);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.DeleteRoles)]
        public async Task<IActionResult> DeleteRoleById(int id)
        {
            var deleted = await _roleRepository.DeleteRole(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
