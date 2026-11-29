using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CourseHub.Lab10.Migrations
{
    // Lab 10: SeedData migration - inserts 3 Roles, 4 Users, 2 Courses
    // Lab 8 Task 2: Created with HasData(), applied, then reverted and reapplied
    // Lab 8 Task 4: Tested duplicate email - rejected by unique index IX_Users_Email
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleId", "RoleName" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Faculty" },
                    { 3, "Student" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "Email", "FullName", "IsActive", "PasswordHash", "ProfilePicturePath", "RoleId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@coursehub.local", "Lab Admin", true, "LAB8_ADMIN_HASH_PLACEHOLDER", null, 1, null },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "faculty@coursehub.local", "Lab Faculty", true, "LAB8_FACULTY_HASH_PLACEHOLDER", null, 2, null },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "student1@coursehub.local", "Student One", true, "LAB8_STUDENT1_HASH_PLACEHOLDER", null, 3, null },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "student2@coursehub.local", "Student Two", true, "LAB8_STUDENT2_HASH_PLACEHOLDER", null, 3, null }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "CourseId", "CourseCode", "CourseTitle", "CreatedAt", "CreatedBy", "Credits", "FacultyId", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "2401CS521", "Building RESTful APIs with ASP.NET Core", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, 3, 2, null, null },
                    { 2, "2401CS301", "Data Structures", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, 3, 2, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2);
        }
    }
}
