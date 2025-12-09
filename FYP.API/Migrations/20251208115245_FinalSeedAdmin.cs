using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYP.API.Migrations
{
    /// <inheritdoc />
    public partial class FinalSeedAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HashedPassword",
                table: "Users",
                newName: "PasswordHash");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "Email", "IsActive", "PasswordHash", "Role", "UserName" },
                values: new object[] { new Guid("96d31623-1f44-4a3c-9a25-b4c72b9a01c6"), new DateTime(2025, 12, 8, 11, 52, 44, 923, DateTimeKind.Utc).AddTicks(2599), "default@fyp-lms.com", true, "AQAAAAIAAYagAAAAEIq00JmzvJD9hQ5QrgWYkWJwLZnTiC/aVh5aRF9+MBlsvZ7+mv0XNwlPzwK2NBnc7w==", 0, "admin" });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "AdminId", "Address", "City", "Cnic", "DateOfBirth", "Email", "FirstName", "IsProfileComplete", "LastName", "PhoneNumber", "Province", "UserId" },
                values: new object[] { new Guid("467de720-d09d-460b-8968-3e83c15d7f84"), "123 Main Street", "Capital City", "00000-0000000-0", new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "default@fyp-lms.com", "System", true, "Admin", "00000000000", 1, new Guid("96d31623-1f44-4a3c-9a25-b4c72b9a01c6") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "AdminId",
                keyValue: new Guid("467de720-d09d-460b-8968-3e83c15d7f84"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("96d31623-1f44-4a3c-9a25-b4c72b9a01c6"));

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "Users",
                newName: "HashedPassword");
        }
    }
}
