using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseHub.Lab10.Migrations
{
    /// <inheritdoc />
    public partial class AllowPendingSubmissionStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Submissions_Status",
                table: "Submissions");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Submissions_Status",
                table: "Submissions",
                sql: "Status IN ('Pending', 'Submitted', 'Graded', 'Late')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Submissions_Status",
                table: "Submissions");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Submissions_Status",
                table: "Submissions",
                sql: "Status IN ('Submitted', 'Graded', 'Late')");
        }
    }
}
