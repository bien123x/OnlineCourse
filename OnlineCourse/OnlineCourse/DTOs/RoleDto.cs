namespace OnlineCourse.DTOs
{
    public class RoleDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int? UserCount { get; set; } = 0;
    }
}
