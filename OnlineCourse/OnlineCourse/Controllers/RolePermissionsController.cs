using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCourse.Data;
using OnlineCourse.DTOs;
using OnlineCourse.Interface;
using OnlineCourse.Models;

namespace OnlineCourse.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RolePermissionsController : Controller
    {
        private readonly IRolePermissionsRepository _rolePermissionsRepository;
        private readonly IGetAllRolePermissions _getAllRolePermissions;
        private readonly AppDbContext _context;
        public RolePermissionsController(IRolePermissionsRepository rolePermissionsRepository, IGetAllRolePermissions getAllRolePermissions, AppDbContext context)
        {
            _rolePermissionsRepository = rolePermissionsRepository;
            _getAllRolePermissions = getAllRolePermissions;
            _context = context;
        }

        [HttpGet("getAllRolePermissions")]
        public async Task<ActionResult> GetAllRolePermissions()
        {
            var rolePermissions = await _getAllRolePermissions.GetAllRolePermissions();
            return Ok(rolePermissions);
        }



        [HttpGet]
        public async Task<ActionResult> GetPermissionsForRole(int roleId)
        {
            var permissions = await _rolePermissionsRepository.GetPermissionsForRole(roleId);
            if (permissions == null)
                return NotFound();
            return Ok(permissions);
        }

        [HttpPut("{roleId}/permissions")]
        public async Task<IActionResult> UpdateRolePermissions(int roleId, [FromBody] UpdateRolePermissionsDto dto)
        {
            var role = await _context.Roles.Include(r => r.RolePermissions)
                                           .FirstOrDefaultAsync(r => r.RoleId == roleId);

            if (role == null) return NotFound();

            // Xóa tất cả RolePermission cũ
            _context.RolePermissions.RemoveRange(role.RolePermissions);

            // Thêm mới
            foreach (var permissionName in dto.Permissions)
            {
                var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.PermissionName == permissionName);
                if (permission != null)
                {
                    role.RolePermissions.Add(new RolePermission
                    {
                        RoleId = roleId,
                        PermissionId = permission.PermissionId
                    });
                }
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult> AddPermissionToRole(int roleId, int permissionId)
        {
            try
            {
                var rolePermission = await _rolePermissionsRepository.AddPermissionToRole(roleId, permissionId);
                if (rolePermission == null)
                    return NotFound("Role or Permission not found.");
                return CreatedAtAction(nameof(GetPermissionsForRole), new { roleId = roleId }, rolePermission);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> RemovePermissionFromRole(int roleId, int permissionId)
        {
            try
            {
                await _rolePermissionsRepository.RemovePermissionFromRole(roleId, permissionId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}