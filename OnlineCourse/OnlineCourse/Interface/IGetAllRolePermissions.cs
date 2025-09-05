using OnlineCourse.DTOs;

namespace OnlineCourse.Interface
{
    public interface IGetAllRolePermissions
    {
        Task<ICollection<RolePermissionDto>> GetAllRolePermissions();
    }
}
