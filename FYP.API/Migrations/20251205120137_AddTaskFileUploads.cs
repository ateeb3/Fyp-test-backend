using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYP.API.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskFileUploads : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SubmissionText",
                table: "TaskSubmissions");

            migrationBuilder.AlterColumn<string>(
                name: "Feedback",
                table: "TaskSubmissions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Comments",
                table: "TaskSubmissions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubmissionUrl",
                table: "TaskSubmissions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AttachmentUrl",
                table: "Tasks",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Comments",
                table: "TaskSubmissions");

            migrationBuilder.DropColumn(
                name: "SubmissionUrl",
                table: "TaskSubmissions");

            migrationBuilder.DropColumn(
                name: "AttachmentUrl",
                table: "Tasks");

            migrationBuilder.AlterColumn<string>(
                name: "Feedback",
                table: "TaskSubmissions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubmissionText",
                table: "TaskSubmissions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
