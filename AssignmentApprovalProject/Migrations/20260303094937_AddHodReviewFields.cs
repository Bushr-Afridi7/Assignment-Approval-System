using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssignmentApprovalProject.Migrations
{
    /// <inheritdoc />
    public partial class AddHodReviewFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HODRemarks",
                table: "Assignments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HODStatus",
                table: "Assignments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TeacherStatus",
                table: "Assignments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HODRemarks",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "HODStatus",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "TeacherStatus",
                table: "Assignments");
        }
    }
}
