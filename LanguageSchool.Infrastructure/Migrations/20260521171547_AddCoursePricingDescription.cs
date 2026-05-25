using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageSchool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCoursePricingDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CourseEnrollments_StudentId",
                table: "CourseEnrollments");

            migrationBuilder.CreateIndex(
                name: "IX_ExamRegistrations_StudentId_ExamId",
                table: "ExamRegistrations",
                columns: new[] { "StudentId", "ExamId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_CourseEnrollments_StudentId_CourseId",
                table: "CourseEnrollments",
                columns: new[] { "StudentId", "CourseId" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ExamRegistrations_StudentId_ExamId",
                table: "ExamRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_CourseEnrollments_StudentId_CourseId",
                table: "CourseEnrollments");

            migrationBuilder.CreateIndex(
                name: "IX_CourseEnrollments_StudentId",
                table: "CourseEnrollments",
                column: "StudentId");
        }
    }
}
