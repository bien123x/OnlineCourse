using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineCourse.Migrations
{
    /// <inheritdoc />
    public partial class AddPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 1,
                column: "PermissionName",
                value: "UsersView");

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 2,
                columns: new[] { "Description", "PermissionName" },
                values: new object[] { "Allows creating new users", "UsersCreate" });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "PermissionId", "Description", "PermissionName" },
                values: new object[,]
                {
                    { 3, "Allows editing user information", "UsersEdit" },
                    { 4, "Allows deleting users", "UsersDelete" },
                    { 5, "Allows viewing role list", "RolesView" },
                    { 6, "Allows creating roles", "RolesCreate" },
                    { 7, "Allows editing roles", "RolesEdit" },
                    { 8, "Allows deleting roles", "RolesDelete" },
                    { 9, "Allows viewing courses", "CoursesView" },
                    { 10, "Allows creating courses", "CoursesCreate" },
                    { 11, "Allows editing courses", "CoursesEdit" },
                    { 12, "Allows deleting courses", "CoursesDelete" },
                    { 13, "Allows viewing lessons", "LessonsView" },
                    { 14, "Allows creating lessons", "LessonsCreate" },
                    { 15, "Allows editing lessons", "LessonsEdit" },
                    { 16, "Allows deleting lessons", "LessonsDelete" },
                    { 17, "Allows viewing enrollments", "EnrollmentsView" },
                    { 18, "Allows managing enrollments", "EnrollmentsManage" },
                    { 19, "Allows viewing payments", "PaymentsView" },
                    { 20, "Allows managing payments", "PaymentsManage" },
                    { 21, "Allows viewing logs", "LogsView" },
                    { 22, "Allows viewing system permissions", "SystemView" },
                    { 23, "Allows managing system permissions", "SystemManage" }
                });

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 1,
                column: "AssignedAt",
                value: new DateTime(2025, 8, 29, 2, 51, 59, 335, DateTimeKind.Utc).AddTicks(6705));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 2,
                column: "AssignedAt",
                value: new DateTime(2025, 8, 29, 2, 51, 59, 335, DateTimeKind.Utc).AddTicks(6707));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 29, 2, 51, 59, 335, DateTimeKind.Utc).AddTicks(6570));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 29, 2, 51, 59, 335, DateTimeKind.Utc).AddTicks(6610));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 23);

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 1,
                column: "PermissionName",
                value: "ViewUsers");

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "PermissionId",
                keyValue: 2,
                columns: new[] { "Description", "PermissionName" },
                values: new object[] { "Allows editing user information", "EditUsers" });

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 1,
                column: "AssignedAt",
                value: new DateTime(2025, 8, 25, 7, 48, 3, 97, DateTimeKind.Utc).AddTicks(1835));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 2,
                column: "AssignedAt",
                value: new DateTime(2025, 8, 25, 7, 48, 3, 97, DateTimeKind.Utc).AddTicks(1836));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 7, 48, 3, 97, DateTimeKind.Utc).AddTicks(1757));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 7, 48, 3, 97, DateTimeKind.Utc).AddTicks(1760));
        }
    }
}
