using Microsoft.AspNetCore.Mvc;
using OnlineCourse.DTOs;

namespace OnlineCourse.Interface
{
    public interface IGetAllRolePermissions
    {
        Task<ICollection<RolePermissionDto>> GetAllRolePermissions();
        Task<RolePermissionDto> UpdateRolePermissions(int roleId, UpdateRolePermissionsDto dto);
    }
}
