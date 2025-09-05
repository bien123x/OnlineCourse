
using Microsoft.EntityFrameworkCore;
using OnlineCourse.Data;
using OnlineCourse.DTOs;
using OnlineCourse.Interface;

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
    }
}
