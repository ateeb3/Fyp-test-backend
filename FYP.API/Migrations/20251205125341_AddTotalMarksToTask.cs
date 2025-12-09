using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYP.API.Migrations
{
    /// <inheritdoc />
    public partial class AddTotalMarksToTask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TotalMarks",
                table: "Tasks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalMarks",
                table: "Tasks");
        }
    }
}
