using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssignmentApprovalProject.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignedTeacherFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignedTeacherId",
                table: "Assignments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_AssignedTeacherId",
                table: "Assignments",
                column: "AssignedTeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_AspNetUsers_AssignedTeacherId",
                table: "Assignments",
                column: "AssignedTeacherId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_AspNetUsers_AssignedTeacherId",
                table: "Assignments");

            migrationBuilder.DropIndex(
                name: "IX_Assignments_AssignedTeacherId",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "AssignedTeacherId",
                table: "Assignments");
        }
    }
}
