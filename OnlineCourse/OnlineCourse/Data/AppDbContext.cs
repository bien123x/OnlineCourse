using Microsoft.EntityFrameworkCore;
using OnlineCourse.Models;

namespace OnlineCourse.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; } // Nếu dùng

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique();

            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleName)
                .IsUnique();
            modelBuilder.Entity<Permission>()
                .HasIndex(p => p.PermissionName)
                .IsUnique();

            modelBuilder.Entity<Role>()
                .HasData(
                    new Role { RoleId = 1, RoleName = "Admin" },
                    new Role { RoleId = 2, RoleName = "Teacher" },
                    new Role { RoleId = 3, RoleName = "Student" }
                );
            modelBuilder.Entity<User>()
                .HasData(
                    new User
                    {
                        UserId = 1,
                        UserName = "admin",
                        Email = "admin@gmail.com",
                        Password = "123",
                        FullName = "Đào Quang Biên",
                        DateOfBirth = new DateTime(2004, 6, 16),
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    },
                    new User
                    {
                        UserId = 2,
                        UserName = "user",
                        Email = "user@gmail.com",
                        Password = "123",
                        FullName = "Đào Quang Triển",
                        DateOfBirth = new DateTime(2008, 6, 16),
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    }
                );

            modelBuilder.Entity<Permission>()
                .HasData(
                    // Users
                    new Permission { PermissionId = 1, PermissionName = "UsersView", Description = "Allows viewing user list" },
                    new Permission { PermissionId = 2, PermissionName = "UsersCreate", Description = "Allows creating new users" },
                    new Permission { PermissionId = 3, PermissionName = "UsersEdit", Description = "Allows editing user information" },
                    new Permission { PermissionId = 4, PermissionName = "UsersDelete", Description = "Allows deleting users" },

                    // Roles
                    new Permission { PermissionId = 5, PermissionName = "RolesView", Description = "Allows viewing role list" },
                    new Permission { PermissionId = 6, PermissionName = "RolesCreate", Description = "Allows creating roles" },
                    new Permission { PermissionId = 7, PermissionName = "RolesEdit", Description = "Allows editing roles" },
                    new Permission { PermissionId = 8, PermissionName = "RolesDelete", Description = "Allows deleting roles" },

                    // Courses
                    new Permission { PermissionId = 9, PermissionName = "CoursesView", Description = "Allows viewing courses" },
                    new Permission { PermissionId = 10, PermissionName = "CoursesCreate", Description = "Allows creating courses" },
                    new Permission { PermissionId = 11, PermissionName = "CoursesEdit", Description = "Allows editing courses" },
                    new Permission { PermissionId = 12, PermissionName = "CoursesDelete", Description = "Allows deleting courses" },

                    // Lessons
                    new Permission { PermissionId = 13, PermissionName = "LessonsView", Description = "Allows viewing lessons" },
                    new Permission { PermissionId = 14, PermissionName = "LessonsCreate", Description = "Allows creating lessons" },
                    new Permission { PermissionId = 15, PermissionName = "LessonsEdit", Description = "Allows editing lessons" },
                    new Permission { PermissionId = 16, PermissionName = "LessonsDelete", Description = "Allows deleting lessons" },

                    // Enrollments
                    new Permission { PermissionId = 17, PermissionName = "EnrollmentsView", Description = "Allows viewing enrollments" },
                    new Permission { PermissionId = 18, PermissionName = "EnrollmentsManage", Description = "Allows managing enrollments" },

                    // Payments
                    new Permission { PermissionId = 19, PermissionName = "PaymentsView", Description = "Allows viewing payments" },
                    new Permission { PermissionId = 20, PermissionName = "PaymentsManage", Description = "Allows managing payments" },

                    // Logs
                    new Permission { PermissionId = 21, PermissionName = "LogsView", Description = "Allows viewing logs" },

                    // System Permissions
                    new Permission { PermissionId = 22, PermissionName = "SystemView", Description = "Allows viewing system permissions" },
                    new Permission { PermissionId = 23, PermissionName = "SystemManage", Description = "Allows managing system permissions" }
                );

            modelBuilder.Entity<RolePermission>()
                .HasData(
                    // ===== Admin: full quyền =====
                    new RolePermission { RolePermissionId = 1, RoleId = 1, PermissionId = 1 },
                    new RolePermission { RolePermissionId = 2, RoleId = 1, PermissionId = 2 },
                    new RolePermission { RolePermissionId = 3, RoleId = 1, PermissionId = 3 },
                    new RolePermission { RolePermissionId = 4, RoleId = 1, PermissionId = 4 },
                    new RolePermission { RolePermissionId = 5, RoleId = 1, PermissionId = 5 },
                    new RolePermission { RolePermissionId = 6, RoleId = 1, PermissionId = 6 },
                    new RolePermission { RolePermissionId = 7, RoleId = 1, PermissionId = 7 },
                    new RolePermission { RolePermissionId = 8, RoleId = 1, PermissionId = 8 },
                    new RolePermission { RolePermissionId = 9, RoleId = 1, PermissionId = 9 },
                    new RolePermission { RolePermissionId = 10, RoleId = 1, PermissionId = 10 },
                    new RolePermission { RolePermissionId = 11, RoleId = 1, PermissionId = 11 },
                    new RolePermission { RolePermissionId = 12, RoleId = 1, PermissionId = 12 },
                    new RolePermission { RolePermissionId = 13, RoleId = 1, PermissionId = 13 },
                    new RolePermission { RolePermissionId = 14, RoleId = 1, PermissionId = 14 },
                    new RolePermission { RolePermissionId = 15, RoleId = 1, PermissionId = 15 },
                    new RolePermission { RolePermissionId = 16, RoleId = 1, PermissionId = 16 },
                    new RolePermission { RolePermissionId = 17, RoleId = 1, PermissionId = 17 },
                    new RolePermission { RolePermissionId = 18, RoleId = 1, PermissionId = 18 },
                    new RolePermission { RolePermissionId = 19, RoleId = 1, PermissionId = 19 },
                    new RolePermission { RolePermissionId = 20, RoleId = 1, PermissionId = 20 },
                    new RolePermission { RolePermissionId = 21, RoleId = 1, PermissionId = 21 },
                    new RolePermission { RolePermissionId = 22, RoleId = 1, PermissionId = 22 },
                    new RolePermission { RolePermissionId = 23, RoleId = 1, PermissionId = 23 },

                    // ===== Teacher =====
                    new RolePermission { RolePermissionId = 100, RoleId = 2, PermissionId = 9 },  // ViewCourses
                    new RolePermission { RolePermissionId = 101, RoleId = 2, PermissionId = 10 }, // CreateCourses
                    new RolePermission { RolePermissionId = 102, RoleId = 2, PermissionId = 11 }, // EditCourses
                    new RolePermission { RolePermissionId = 103, RoleId = 2, PermissionId = 12 }, // DeleteCourses

                    new RolePermission { RolePermissionId = 104, RoleId = 2, PermissionId = 13 }, // ViewLessons
                    new RolePermission { RolePermissionId = 105, RoleId = 2, PermissionId = 14 }, // CreateLessons
                    new RolePermission { RolePermissionId = 106, RoleId = 2, PermissionId = 15 }, // EditLessons
                    new RolePermission { RolePermissionId = 107, RoleId = 2, PermissionId = 16 }, // DeleteLessons

                    new RolePermission { RolePermissionId = 108, RoleId = 2, PermissionId = 17 }, // ViewEnrollments
                    new RolePermission { RolePermissionId = 109, RoleId = 2, PermissionId = 18 }, // ManageEnrollments

                    // ===== Student =====
                    new RolePermission { RolePermissionId = 200, RoleId = 3, PermissionId = 9 },  // ViewCourses
                    new RolePermission { RolePermissionId = 201, RoleId = 3, PermissionId = 13 }, // ViewLessons
                    new RolePermission { RolePermissionId = 202, RoleId = 3, PermissionId = 17 }  // ViewEnrollments
                );
            modelBuilder.Entity<UserRole>()
                .HasData(
                    new UserRole
                    {
                        UserRoleId = 1,
                        UserId = 1, // Admin User
                        RoleId = 1 // Admin
                    },
                    new UserRole
                    {
                        UserRoleId = 2,
                        UserId = 2, // User 
                        RoleId = 2 // Teacher
                    }
                );
        }
    }
}
