namespace OnlineCourse.DTOs
{
    public class RolePermissionDto
    {
        public int roleId { get; set; }
        public string roleName { get; set; } = default!;
        public string[] permissions { get; set; } = default!;
    }
}
