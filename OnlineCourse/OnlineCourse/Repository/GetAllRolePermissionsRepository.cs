
using Microsoft.EntityFrameworkCore;
using OnlineCourse.Data;
using OnlineCourse.DTOs;
using OnlineCourse.Interface;
using OnlineCourse.Models;

namespace OnlineCourse.Repository
{
    public class GetAllRolePermissionsRepository : IGetAllRolePermissions
    {
        private readonly AppDbContext _context;

        public GetAllRolePermissionsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ICollection<RolePermissionDto>> GetAllRolePermissions()
        {
            var roles = await _context.Roles
                .Include(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
                .ToListAsync();

            var result = roles.Select(r => new RolePermissionDto
            {
                roleId = r.RoleId,
                roleName = r.RoleName,
                permissions = r.RolePermissions.Select(rp => rp.Permission.PermissionName).ToArray()
            }).ToList();

            return result;
        }

        public async Task<RolePermissionDto> UpdateRolePermissions(int roleId, UpdateRolePermissionsDto dto)
        {
            var role = await _context.Roles
        .Include(r => r.RolePermissions)
        .ThenInclude(rp => rp.Permission) // cần Include Permission để lấy PermissionName
        .FirstOrDefaultAsync(r => r.RoleId == roleId);

            if (role == null)
                throw new Exception("Role not found");

            // Xóa quyền cũ
            _context.RolePermissions.RemoveRange(role.RolePermissions);

            // Thêm quyền mới
            foreach (var permissionName in dto.Permissions)
            {
                var permission = await _context.Permissions
                    .FirstOrDefaultAsync(p => p.PermissionName == permissionName);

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

            // Build lại DTO từ dữ liệu mới
            var updatedRole = await _context.Roles
                .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
                .FirstOrDefaultAsync(r => r.RoleId == roleId);

            return new RolePermissionDto
            {
                roleId = updatedRole!.RoleId,
                roleName = updatedRole.RoleName,
                permissions = updatedRole.RolePermissions
                    .Select(rp => rp.Permission.PermissionName)
                    .ToArray()
            };
        }
    }
}
